#!/bin/sh

DATAPATH='./Scripts/Misc/DataPath.cs'

# Check if it's running in the correct folder.
error_path() {
    if [ ! -d "$1" ]; then
        echo "The $1 folder was not found."
        echo "This script must be run from within the WalkUO folder. Exiting..."
        exit 1
    fi
}

# Expand a leading ~ and $VAR / ${VAR}, since the path is read as plain text.
expand_path() {
    printf '%s\n' "$1" | awk '
    {
        p = $0
        if (p == "~" || substr(p, 1, 2) == "~/")
            p = ENVIRON["HOME"] substr(p, 2)
        out = ""
        while (match(p, /\$(\{[A-Za-z_][A-Za-z0-9_]*\}|[A-Za-z_][A-Za-z0-9_]*)/)) {
            name = substr(p, RSTART + 1, RLENGTH - 1)
            gsub(/[{}]/, "", name)
            value = (name in ENVIRON) ? ENVIRON[name] : substr(p, RSTART, RLENGTH)
            out = out substr(p, 1, RSTART - 1) value
            p = substr(p, RSTART + RLENGTH)
        }
        print out p
    }'
}

error_path 'Scripts'

# The UO client folder is the CustomPath in DataPath.cs. The container mounts it
# at the same path, so the same setting works with and without Docker.
CLIENT_PATH=$(sed -n 's|^\s*private static string CustomPath = @"\(.*\)";.*|\1|p' "$DATAPATH" | sed 's|""|"|g')

if [ ! -d "$CLIENT_PATH" ]; then

    [ -n "$CLIENT_PATH" ] && echo "The '$CLIENT_PATH' folder was not found."

    while :; do
        printf 'Enter the Ultima Online client folder: '
        read -r input || exit 1

        input=${input#\"}; input=${input%\"}
        input=${input#\'}; input=${input%\'}

        if [ -z "$input" ]; then
            echo "No folder entered. Exiting..."
            exit 1
        fi

        CLIENT_PATH=$(expand_path "$input")

        [ -d "$CLIENT_PATH" ] && break

        echo "The '$CLIENT_PATH' folder was not found. Try again, or leave it empty to exit."
    done

    CLIENT_PATH=$(cd "$CLIENT_PATH" && pwd)

    # Escape for a C# verbatim string ("" for "), then for the sed replacement.
    escaped=$(printf '%s' "$CLIENT_PATH" | sed -e 's|"|""|g' -e 's|[\\&|]|\\&|g')

    sed -Ei "s|^(\s*private static string CustomPath =) .*;|\1 @\"$escaped\";|" "$DATAPATH"

    echo "CustomPath saved to $DATAPATH."
fi

if [ ! -f 'WalkUO.exe' ]; then

    echo "The WalkUO.exe executable was not found. Trying to compile the server..."

    error_path 'Server'

    # Compile WalkUO.exe using the walkuo image
    docker run --rm -it -v "$(pwd)":/app:Z walkuo \
      sh -c "TERM= mcs -langversion:5 -optimize+ -unsafe -t:exe -out:WalkUO.exe -win32icon:Server/walkuo.ico -nowarn:219,414 -d:NEWTIMERS -d:NEWPARENT -d:MONO -reference:System.Drawing -recurse:'Server/*.cs'"

    if [ ! -f 'WalkUO.exe' ]; then
        echo "The compilation must have failed. The WalkUO.exe executable was not found."
        exit 1
    fi

fi

sed -Ei 's|<!--(<dllmap.+/>)-->|\1|' WalkUO.exe.config

# Run
docker run --rm -it \
  -p 2593:2593 \
  -v "$(pwd)":/app:Z \
  -v "$CLIENT_PATH":"$CLIENT_PATH":ro,Z \
  walkuo

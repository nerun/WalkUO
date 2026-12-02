#!/bin/sh

# Edit this line
CLIENT_PATH="/full/path/to/yours/UO/Client/folder"

# Check if it's running in the correct folder.
error_path() {
    if [ ! -d "$1" ]; then
        echo "The $1 folder was not found."
        echo "This script must be run from within the WalkUO folder. Exiting..."
        exit 1
    fi
}

if [ ! -f 'WalkUO.exe' ]; then

    echo "The WalkUO.exe executable was not found. Trying to compile the server..."

    error_path 'Server'

    # Compile WalkUO.exe using the walkuo image
    docker run --rm -it -v "$(pwd)":/app:Z walkuo \
      sh -c "TERM=dumb mcs -langversion:5 -optimize+ -unsafe -t:exe -out:WalkUO.exe -win32icon:Server/walkuo.ico -nowarn:219,414 -d:NEWTIMERS -d:NEWPARENT -d:MONO -reference:System.Drawing -recurse:'Server/*.cs'"

    if [ ! -f 'WalkUO.exe' ]; then
        echo "The compilation must have failed. The WalkUO.exe executable was not found."
        exit 1
    fi

fi

error_path 'Scripts'

if [ ! -d "$CLIENT_PATH" ]; then
    echo "The '$CLIENT_PATH' folder was not found."
    exit 1
fi

sed -Ei 's|(private static string CustomPath =) null;|\1 @"/UO/Client";|' ./Scripts/Misc/DataPath.cs
sed -Ei 's|<!--(<dllmap.+/>)-->|\1|' WalkUO.exe.config

# Run
docker run --rm -it \
  -p 2593:2593 \
  -v "$(pwd)":/app:Z \
  -v "$CLIENT_PATH":/UO/Client:ro,Z \
  walkuo

<p align="center">
    <img src="Server/icon_media/walkuo-512.png" width="256">
</p>

# WalkUO

WalkUO is a fork of RunUO, an Ultima Online server emulator, focused on long-term support (LTS) and gradual evolution.

## Configuration

### Set the UO client folder (DataPath)

On Windows, the server finds the Ultima Online client through the registry. If it is not found (always the case on Linux), the server asks for the folder on startup:

```console
Enter the Ultima Online directory:
> ~/UO/Client
Save this directory as CustomPath in Scripts/Misc/DataPath.cs? (y/n)
```

- `~`, `$HOME`, `${VAR}` and `%VAR%` are expanded.
- If the folder does not exist, the server asks again. Leave it empty to skip.
- Press `y` to save it, so the server does not ask again on later runs.

Alternatively, open `Scripts/Misc/DataPath.cs` and find:

```csharp
private static string CustomPath = null;
```

Change to:

```csharp
private static string CustomPath = @"/full/path/to/your/UO/Client/folder";
```

## Build

Inside the WalkUO folder, run the following command:

#### Windows

```console
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc /optimize /unsafe /t:exe /out:WalkUO.exe /win32icon:Server\walkuo.ico /d:NEWTIMERS /d:NEWPARENT /recurse:Server\\*.cs
```

#### Linux (MONO)

```console
TERM= mcs -langversion:5 -optimize+ -unsafe -t:exe -out:WalkUO.exe -win32icon:Server/walkuo.ico -nowarn:219,414 -d:NEWTIMERS -d:NEWPARENT -d:MONO -reference:System.Drawing -recurse:'Server/*.cs'
```

To run the server:

```console
mono WalkUO.exe
```

> [!note]
>
> `TERM=` (empty) avoids Mono console initialization failures (`File must be smaller than 4K`) with larger terminfo entries, such as `xterm-256color`, when compiling.
>
> When running, the server switches to `TERM=xterm-color` automatically when needed. It requires the ncurses terminfo database (e.g. the `ncurses-base`, `ncurses-term` or `ncurses-terminfo` package, depending on the distribution).

## Usage

### Console commands

Once the server has started, you can type commands in its console and press Enter, without logging in with a client. Type `help` to list them:

| Command | Description |
|---|---|
| `save` | Saves the world. |
| `shutdown` | Saves the world, then shuts down the server. |
| `shutdown nosave` | Shuts down the server without saving. |
| `restart` | Saves the world, then restarts the server. |
| `restart nosave` | Restarts the server without saving. |
| `online` | Lists the online players: account, character name and IP. |
| `bc <message>` | Sends a message to all players. |
| `sc <message>` | Sends a message to the online staff only. |
| `hear` | Toggles copying all players' speech to the console. |
| `kick <name>` | Disconnects a player. |
| `ban <name>` | Disconnects a player and bans their account. |
| `pages` | Lists the help requests (page queue), numbered. |
| `pages view <n>` | Shows the message of page `<n>`. |
| `pages remove <n>` | Removes page `<n>` from the queue. |
| `pages handle <n> <message>` | Answers page `<n>` and removes it from the queue. |
| `pages clear` | Removes all listed pages from the queue. |
| `help` | Shows the list of commands. |

- `kick` and `ban` accept the full character name or the beginning of it, as long as only one online player matches. Names are not case-sensitive.
- Page numbers refer to the last `pages` listing. Run `pages` again to refresh it.
- To lift a ban, use the in-game admin gump (`[Admin`).
- The console commands are disabled when the server runs as a Windows service (`-service`).
- The console commands were ported from [ServUO](https://github.com/ServUO/ServUO) (The ServUO Team, GPLv2); the `hear` command was originally written by Zippy.

Example:

```console
online
- Account: john, Name: Johnny, IP: 192.168.0.10
bc The server will restart in 5 minutes.
[World]: The server will restart in 5 minutes.
restart
```

## Client

I recommend using [ClassicUO](https://github.com/ClassicUO/ClassicUO) to connect to the server. It's a modern, open-source implementation that offers a number of quality-of-life improvements, such as adjustable resolution, among others.

## Modern Alternatives to RunUO/WalkUO

If you are looking for a modern emulator, in tune with the latest expansions and most recent updates of *Ultima Online*, and supported by an active and vibrant community, give **ServUO** a try.

* Community: [https://www.servuo.dev](https://www.servuo.dev)
* Source code: [https://github.com/ServUO/ServUO](https://github.com/ServUO/ServUO)

If you are looking for an even more modern and highly promising emulator, still in development and not yet production-ready, give **ModernUO** a try.

* Website: [https://modernuo.com](https://modernuo.com)
* Community (Discord): [https://muo.gg/discord](https://muo.gg/discord)
* Source code: [https://github.com/modernuo/ModernUO](https://github.com/modernuo/ModernUO)

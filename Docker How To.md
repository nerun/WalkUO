# Docker How To

### 1. Update DataPath

Open `Scripts/Misc/DataPath.cs` and find:

```csharp
private static string CustomPath = null;
```

Change to:

```csharp
private static string CustomPath = @"/UO/Client";
```

If you are running WalkUO via Docker and using our script below, the path should be `@"/UO/Client"`.

### 2. Update WalkUO.exe.config

Open `WalkUO.exe.config` and find:

```xml
<!--<dllmap dll="libz" target="/lib/x86_64-linux-gnu/libz.so.1" />-->
```

Uncomment removing `<!--` and `-->`:

```xml
<dllmap dll="libz" target="/lib/x86_64-linux-gnu/libz.so.1" />
```

### 3. Build Docker Image

Run from within **WalkUO** folder:

```bash
docker build -t walkuo .
```

### 4. Compile and Run Server

Open `docker-run.sh` and find:

```bash
CLIENT_PATH="/full/path/to/yours/UO/Client/folder"
```

Change to... Well... The full path to yours UO Client folder.

Run from within **WalkUO** folder:

```bash
chmod +x docker-run.sh
./docker-build.sh
```

### 5. Connect

1. Redirect the port on the router. Forward TCP port 2593 to your machine's IP address on the local network (usually `192.168.xx.xx`). Set this IP address on the router (reserve it via DHCP), otherwise the redirection will break when it changes.
2. Open the port in the host's firewall, if there is one active (ufw, nftables, etc.): allow inbound 2593/tcp.
3. Players connect using your public IP address or DNS name, port 2593. Within your network, you use `127.0.0.1:2593`.

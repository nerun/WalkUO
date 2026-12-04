# Docker How To

There is no need to update the `Scripts/Misc/DataPath.cs` and `WalkUO.exe.config`, the script will do it for you.

### 1. Build Docker Image

Run from within **WalkUO** folder:

```bash
docker build -t walkuo .
```

### 2. Compile and Run Server

Run from within **WalkUO** folder:

```bash
chmod +x docker-run.sh
./docker-run.sh
```

If no UO client folder is set in `Scripts/Misc/DataPath.cs` (`CustomPath`), the script asks for it (`~` and `$HOME` are expanded) and saves it there. The container mounts the client at the same path, so the setting also works when running the server without Docker.

### 3. Connect

1. Redirect the port on the router. Forward TCP port 2593 to your machine's IP address on the local network (usually `192.168.xx.xx`). Set this IP address on the router (reserve it via DHCP), otherwise the redirection will break when it changes.
2. Open the port in the host's firewall, if there is one active (ufw, nftables, etc.): allow inbound 2593/tcp.
3. Players connect using your public IP address or DNS name, port 2593. Within your network, you use `127.0.0.1:2593`.

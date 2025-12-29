# EQ Login Server Swap (EQLSS)

A lightweight Windows application for managing and switching between multiple EverQuest login servers.

## Features

### Server Management
- **Multiple Server Profiles** - Store unlimited server configurations with custom names
- **Quick Switching** - Change login servers with a single click
- **Auto-Detection** - Automatically detect unknown servers in `eqhost.txt` and prompt to add them
- **Full GUI Management** - Add, edit, and delete servers without editing text files

### Server Configuration
Each server profile stores:
- Server name (for easy identification)
- Host address
- Port number
- Custom launch command (default: `eqgame.exe patchme`)

### Launch Integration
- **One-Click Launch** - Launch EverQuest directly from the app with the selected server
- **Custom Launch Commands** - Configure different launch parameters per server (e.g., `/login:username`)
- **Current Server Display** - Shows which server is currently configured in `eqhost.txt`

## How It Works

EQLSS modifies the `eqhost.txt` file in your EverQuest directory to point to different login servers. This allows you to easily switch between:
- Official EverQuest servers
- EverQuest emulator servers
- Test servers
- Private servers

## Installation

1. Download `EQLSSwap.exe` and `eqhost_swap.ini` from the [latest release](https://github.com/KalebTheMaker/EQLSS/releases)
2. Copy both files to your EverQuest folder (where `eqgame.exe` is located)
3. Run `EQLSSwap.exe`

**Requirements:** .NET 10 Runtime (or compatible version)

## Usage

### Switching Servers
1. Select a server from the dropdown list
2. Click **"Switch Server"**
3. The `eqhost.txt` file will be updated automatically

### Managing Servers
1. Click **"Manage Servers"**
2. Use the form to add, edit, or delete server profiles
3. Configure custom launch commands if needed

### Launching EverQuest
1. Select your desired server
2. Click **"Launch EQ"**
3. EverQuest will start with the selected server configuration

### Adding Unknown Servers
If EQLSS detects a server in `eqhost.txt` that's not in your configuration:
- A prompt will ask if you want to add it
- Enter a name for the server
- It will be automatically added to your server list

## Configuration File

Server configurations are stored in `eqhost_swap.ini` in the same folder as the executable.

Example format:
```ini
[Server1]
Name=EQEmulator Official
Host=login.eqemulator.net
Port=5999
LaunchCommand=eqgame.exe patchme

[Server2]
Name=Custom Server
Host=127.0.0.1
Port=5998
LaunchCommand=eqgame.exe patchme /login:mycharacter
```

## Building from Source

```bash
git clone git@github.com:KalebTheMaker/EQLSS.git
cd EQLSS
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

The built files will be in `bin\Release\net10.0-windows\win-x64\publish\`

## License

Open source - feel free to use, modify, and distribute.

## Support

For issues or feature requests, please open an issue on [GitHub](https://github.com/KalebTheMaker/EQLSS/issues).

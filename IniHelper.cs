namespace EQLSSwap;

public class ServerInfo
{
    public string Name { get; set; } = "";
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string LaunchCommand { get; set; } = "eqgame.exe patchme";

    public override string ToString()
    {
        return Name;
    }
}

public class IniHelper
{
    public static List<ServerInfo> ReadServers(string filePath)
    {
        var servers = new List<ServerInfo>();
        
        if (!File.Exists(filePath))
            return servers;

        var lines = File.ReadAllLines(filePath);
        ServerInfo? currentServer = null;

        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            
            if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
            {
                if (currentServer != null)
                    servers.Add(currentServer);
                
                currentServer = new ServerInfo();
            }
            else if (currentServer != null && trimmed.Contains("="))
            {
                var parts = trimmed.Split('=', 2);
                var key = parts[0].Trim();
                var value = parts[1].Trim();

                switch (key.ToLower())
                {
                    case "name":
                        currentServer.Name = value;
                        break;
                    case "host":
                        currentServer.Host = value;
                        break;
                    case "port":
                        if (int.TryParse(value, out int port))
                            currentServer.Port = port;
                        break;
                    case "launchcommand":
                        currentServer.LaunchCommand = value;
                        break;
                }
            }
        }

        if (currentServer != null)
            servers.Add(currentServer);

        return servers;
    }

    public static void WriteEQHost(string filePath, ServerInfo server)
    {
        var content = $"[LoginServer]\nHost={server.Host}:{server.Port}\n";
        File.WriteAllText(filePath, content);
    }

    public static string ReadCurrentEQHost(string filePath)
    {
        if (!File.Exists(filePath))
            return "eqhost.txt not found";

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("Host=", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed.Substring(5); // Remove "Host=" prefix
            }
        }
        
        return "No host configured";
    }

    public static void SaveServers(string filePath, List<ServerInfo> servers)
    {
        var lines = new List<string>();
        
        for (int i = 0; i < servers.Count; i++)
        {
            var server = servers[i];
            lines.Add($"[Server{i + 1}]");
            lines.Add($"Name={server.Name}");
            lines.Add($"Host={server.Host}");
            lines.Add($"Port={server.Port}");
            lines.Add($"LaunchCommand={server.LaunchCommand}");
            
            if (i < servers.Count - 1)
                lines.Add("");
        }
        
        File.WriteAllLines(filePath, lines);
    }
}

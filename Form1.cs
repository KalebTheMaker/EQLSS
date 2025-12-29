namespace EQLSSwap;

public partial class Form1 : Form
{
    private ComboBox serverComboBox;
    private Button switchButton;
    private Button manageButton;
    private Button launchButton;
    private Label statusLabel;
    private Label currentHostLabel;
    private List<ServerInfo> servers;
    private string configFilePath;

    public Form1()
    {
        InitializeComponent();
        InitializeControls();
        LoadServers();
    }

    private void InitializeControls()
    {
        this.Text = "EQ Login Server Swap";
        this.Size = new Size(400, 300);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        
        // Set the form icon
        try
        {
            this.Icon = new Icon("eqlsss.ico");
        }
        catch
        {
            // Icon file not found, continue without it
        }

        // Current host label
        currentHostLabel = new Label
        {
            Text = "Current: Loading...",
            Location = new Point(20, 20),
            Size = new Size(340, 20),
            Font = new Font(this.Font.FontFamily, 9, FontStyle.Bold),
            ForeColor = Color.DarkBlue
        };
        this.Controls.Add(currentHostLabel);

        // Server selection label
        var label = new Label
        {
            Text = "Select Server:",
            Location = new Point(20, 50),
            Size = new Size(100, 20)
        };
        this.Controls.Add(label);

        // Server dropdown
        serverComboBox = new ComboBox
        {
            Location = new Point(20, 75),
            Size = new Size(340, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        this.Controls.Add(serverComboBox);

        // Switch button
        switchButton = new Button
        {
            Text = "Switch Server",
            Location = new Point(20, 110),
            Size = new Size(165, 30)
        };
        switchButton.Click += SwitchButton_Click;
        this.Controls.Add(switchButton);

        // Manage servers button
        manageButton = new Button
        {
            Text = "Manage Servers",
            Location = new Point(195, 110),
            Size = new Size(165, 30)
        };
        manageButton.Click += ManageButton_Click;
        this.Controls.Add(manageButton);

        // Launch EQ button
        launchButton = new Button
        {
            Text = "Launch EQ",
            Location = new Point(20, 150),
            Size = new Size(340, 35),
            Font = new Font(this.Font.FontFamily, 10, FontStyle.Bold)
        };
        launchButton.Click += LaunchButton_Click;
        this.Controls.Add(launchButton);

        // Status label
        statusLabel = new Label
        {
            Text = "",
            Location = new Point(20, 195),
            Size = new Size(340, 60),
            ForeColor = Color.Green
        };
        this.Controls.Add(statusLabel);
    }

    private void LoadServers()
    {
        string appPath = Directory.GetCurrentDirectory();
        configFilePath = Path.Combine(appPath, "eqhost_swap.ini");

        servers = IniHelper.ReadServers(configFilePath);
        
        if (servers.Count == 0)
        {
            statusLabel.Text = "Error: eqhost_swap.ini not found or empty!";
            statusLabel.ForeColor = Color.Red;
            switchButton.Enabled = false;
            return;
        }

        serverComboBox.DataSource = servers;
        serverComboBox.SelectedIndex = 0;
        
        UpdateCurrentHostDisplay();
        CheckForUnknownHost();
    }

    private void CheckForUnknownHost()
    {
        string appPath = Directory.GetCurrentDirectory();
        string eqhostPath = Path.Combine(appPath, "eqhost.txt");
        
        string currentHost = IniHelper.ReadCurrentEQHost(eqhostPath);
        
        // Skip if eqhost.txt doesn't exist or has no host
        if (currentHost == "eqhost.txt not found" || currentHost == "No host configured")
            return;
            
        // Parse the current host:port
        var parts = currentHost.Split(':');
        if (parts.Length != 2)
            return;
            
        string host = parts[0];
        if (!int.TryParse(parts[1], out int port))
            return;
        
        // Check if this host:port combination exists in our servers
        bool exists = servers.Any(s => s.Host == host && s.Port == port);
        
        if (!exists)
        {
            var result = MessageBox.Show(
                $"The current host in eqhost.txt is:\n{currentHost}\n\nThis server is not in your server list.\n\nWould you like to add it?",
                "Unknown Server Detected",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
                
            if (result == DialogResult.Yes)
            {
                AddCurrentHostToServers(host, port);
            }
        }
    }

    private void AddCurrentHostToServers(string host, int port)
    {
        string serverName = Microsoft.VisualBasic.Interaction.InputBox(
            "Enter a name for this server:",
            "Add Server",
            $"Server - {host}:{port}");
            
        if (string.IsNullOrWhiteSpace(serverName))
            return;
            
        var newServer = new ServerInfo
        {
            Name = serverName.Trim(),
            Host = host,
            Port = port,
            LaunchCommand = "eqgame.exe patchme"
        };
        
        servers.Add(newServer);
        IniHelper.SaveServers(configFilePath, servers);
        
        // Refresh the dropdown
        LoadServers();
        
        // Select the newly added server
        serverComboBox.SelectedItem = servers.FirstOrDefault(s => s.Host == host && s.Port == port);
        
        statusLabel.Text = $"Added new server: {serverName}";
        statusLabel.ForeColor = Color.Green;
    }

    private void UpdateCurrentHostDisplay()
    {
        string appPath = Directory.GetCurrentDirectory();
        string eqhostPath = Path.Combine(appPath, "eqhost.txt");
        
        string currentHost = IniHelper.ReadCurrentEQHost(eqhostPath);
        currentHostLabel.Text = $"Current: {currentHost}";
    }

    private void SwitchButton_Click(object? sender, EventArgs e)
    {
        if (serverComboBox.SelectedItem is not ServerInfo selectedServer)
            return;

        try
        {
            string appPath = Directory.GetCurrentDirectory();
            string eqhostPath = Path.Combine(appPath, "eqhost.txt");

            IniHelper.WriteEQHost(eqhostPath, selectedServer);

            statusLabel.Text = $"Switched to: {selectedServer.Name}\n{selectedServer.Host}:{selectedServer.Port}";
            statusLabel.ForeColor = Color.Green;
            
            UpdateCurrentHostDisplay();
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Error: {ex.Message}";
            statusLabel.ForeColor = Color.Red;
        }
    }

    private void ManageButton_Click(object? sender, EventArgs e)
    {
        var manageForm = new ManageServersForm(configFilePath);
        manageForm.ShowDialog();
        
        // Reload servers after managing
        LoadServers();
    }

    private void LaunchButton_Click(object? sender, EventArgs e)
    {
        if (serverComboBox.SelectedItem is not ServerInfo selectedServer)
            return;

        try
        {
            string appPath = Directory.GetCurrentDirectory();
            
            // Parse the launch command to separate executable and arguments
            string command = selectedServer.LaunchCommand.Trim();
            string executable;
            string arguments = "";
            
            int firstSpace = command.IndexOf(' ');
            if (firstSpace > 0)
            {
                executable = command.Substring(0, firstSpace);
                arguments = command.Substring(firstSpace + 1);
            }
            else
            {
                executable = command;
            }

            var startInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = Path.Combine(appPath, executable),
                Arguments = arguments,
                WorkingDirectory = appPath,
                UseShellExecute = false
            };

            System.Diagnostics.Process.Start(startInfo);
            
            statusLabel.Text = $"Launched: {command}";
            statusLabel.ForeColor = Color.Green;
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Launch Error: {ex.Message}";
            statusLabel.ForeColor = Color.Red;
        }
    }
}

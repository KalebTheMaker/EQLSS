namespace EQLSSwap;

public partial class ManageServersForm : Form
{
    private ListBox serverListBox;
    private TextBox nameTextBox;
    private TextBox hostTextBox;
    private TextBox portTextBox;
    private TextBox launchCommandTextBox;
    private Button addButton;
    private Button updateButton;
    private Button deleteButton;
    private Button closeButton;
    private List<ServerInfo> servers;
    private string configFilePath;

    public ManageServersForm(string configPath)
    {
        configFilePath = configPath;
        InitializeComponent();
        InitializeControls();
        LoadServers();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.ResumeLayout(false);
    }

    private void InitializeControls()
    {
        this.Text = "Manage Servers";
        this.Size = new Size(600, 520);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;

        // Server list
        var listLabel = new Label
        {
            Text = "Servers:",
            Location = new Point(20, 20),
            Size = new Size(100, 20)
        };
        this.Controls.Add(listLabel);

        serverListBox = new ListBox
        {
            Location = new Point(20, 45),
            Size = new Size(250, 300)
        };
        serverListBox.SelectedIndexChanged += ServerListBox_SelectedIndexChanged;
        this.Controls.Add(serverListBox);

        // Name input
        var nameLabel = new Label
        {
            Text = "Server Name:",
            Location = new Point(300, 45),
            Size = new Size(100, 20)
        };
        this.Controls.Add(nameLabel);

        nameTextBox = new TextBox
        {
            Location = new Point(300, 70),
            Size = new Size(260, 25)
        };
        this.Controls.Add(nameTextBox);

        // Host input
        var hostLabel = new Label
        {
            Text = "Host:",
            Location = new Point(300, 105),
            Size = new Size(100, 20)
        };
        this.Controls.Add(hostLabel);

        hostTextBox = new TextBox
        {
            Location = new Point(300, 130),
            Size = new Size(260, 25)
        };
        this.Controls.Add(hostTextBox);

        // Port input
        var portLabel = new Label
        {
            Text = "Port:",
            Location = new Point(300, 165),
            Size = new Size(100, 20)
        };
        this.Controls.Add(portLabel);

        portTextBox = new TextBox
        {
            Location = new Point(300, 190),
            Size = new Size(260, 25)
        };
        this.Controls.Add(portTextBox);

        // Launch command input
        var launchLabel = new Label
        {
            Text = "Launch Command:",
            Location = new Point(300, 225),
            Size = new Size(150, 20)
        };
        this.Controls.Add(launchLabel);

        launchCommandTextBox = new TextBox
        {
            Location = new Point(300, 250),
            Size = new Size(260, 25),
            PlaceholderText = "eqgame.exe patchme"
        };
        this.Controls.Add(launchCommandTextBox);

        // Add button
        addButton = new Button
        {
            Text = "Add Server",
            Location = new Point(300, 290),
            Size = new Size(120, 30)
        };
        addButton.Click += AddButton_Click;
        this.Controls.Add(addButton);

        // Update button
        updateButton = new Button
        {
            Text = "Update Server",
            Location = new Point(440, 290),
            Size = new Size(120, 30),
            Enabled = false
        };
        updateButton.Click += UpdateButton_Click;
        this.Controls.Add(updateButton);

        // Delete button
        deleteButton = new Button
        {
            Text = "Delete Server",
            Location = new Point(300, 330),
            Size = new Size(120, 30),
            Enabled = false
        };
        deleteButton.Click += DeleteButton_Click;
        this.Controls.Add(deleteButton);

        // Close button
        closeButton = new Button
        {
            Text = "Close",
            Location = new Point(440, 430),
            Size = new Size(120, 30)
        };
        closeButton.Click += (s, e) => this.Close();
        this.Controls.Add(closeButton);
    }

    private void LoadServers()
    {
        servers = IniHelper.ReadServers(configFilePath);
        RefreshServerList();
    }

    private void RefreshServerList()
    {
        serverListBox.Items.Clear();
        foreach (var server in servers)
        {
            serverListBox.Items.Add(server);
        }
    }

    private void ServerListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (serverListBox.SelectedItem is ServerInfo server)
        {
            nameTextBox.Text = server.Name;
            hostTextBox.Text = server.Host;
            portTextBox.Text = server.Port.ToString();
            launchCommandTextBox.Text = server.LaunchCommand;
            updateButton.Enabled = true;
            deleteButton.Enabled = true;
        }
        else
        {
            ClearInputs();
            updateButton.Enabled = false;
            deleteButton.Enabled = false;
        }
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (!ValidateInputs(out string name, out string host, out int port, out string launchCommand))
            return;

        var newServer = new ServerInfo
        {
            Name = name,
            Host = host,
            Port = port,
            LaunchCommand = launchCommand
        };

        servers.Add(newServer);
        SaveServers();
        RefreshServerList();
        ClearInputs();
        MessageBox.Show("Server added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (serverListBox.SelectedItem is not ServerInfo selectedServer)
            return;

        if (!ValidateInputs(out string name, out string host, out int port, out string launchCommand))
            return;

        selectedServer.Name = name;
        selectedServer.Host = host;
        selectedServer.Port = port;
        selectedServer.LaunchCommand = launchCommand;

        SaveServers();
        RefreshServerList();
        ClearInputs();
        MessageBox.Show("Server updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (serverListBox.SelectedItem is not ServerInfo selectedServer)
            return;

        var result = MessageBox.Show(
            $"Are you sure you want to delete '{selectedServer.Name}'?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            servers.Remove(selectedServer);
            SaveServers();
            RefreshServerList();
            ClearInputs();
        }
    }

    private bool ValidateInputs(out string name, out string host, out int port, out string launchCommand)
    {
        name = nameTextBox.Text.Trim();
        host = hostTextBox.Text.Trim();
        port = 0;
        launchCommand = launchCommandTextBox.Text.Trim();
        
        // Use default if empty
        if (string.IsNullOrEmpty(launchCommand))
        {
            launchCommand = "eqgame.exe patchme";
        }

        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Please enter a server name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (string.IsNullOrEmpty(host))
        {
            MessageBox.Show("Please enter a host.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!int.TryParse(portTextBox.Text.Trim(), out port) || port <= 0 || port > 65535)
        {
            MessageBox.Show("Please enter a valid port number (1-65535).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void ClearInputs()
    {
        nameTextBox.Clear();
        hostTextBox.Clear();
        portTextBox.Clear();
        launchCommandTextBox.Clear();
        serverListBox.ClearSelected();
    }

    private void SaveServers()
    {
        IniHelper.SaveServers(configFilePath, servers);
    }
}

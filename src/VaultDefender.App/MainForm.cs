using System.Security.Principal;
using VaultDefender.Shared.Models;

namespace VaultDefender.App;

public class MainForm : Form
{
    private readonly ListBox _vaultList = new();
    private readonly TextBox _vaultPathBox = new();
    private readonly Button _addVaultButton = new();
    private readonly Button _lockAclButton = new();
    private readonly Button _unlockAclButton = new();
    private readonly Label _statusLabel = new();

    public MainForm()
    {
        Text = "VaultDefender Control Panel";
        Width = 900;
        Height = 600;
        BuildUi();
        ShowAdminStatus();
    }

    private void BuildUi()
    {
        _statusLabel.Left = 20;
        _statusLabel.Top = 20;
        _statusLabel.Width = 800;

        _vaultPathBox.Left = 20;
        _vaultPathBox.Top = 60;
        _vaultPathBox.Width = 600;
        _vaultPathBox.Text = @"C:\Vault";

        _addVaultButton.Left = 640;
        _addVaultButton.Top = 58;
        _addVaultButton.Width = 160;
        _addVaultButton.Text = "Add Vault";
        _addVaultButton.Click += (_, _) => AddVault();

        _vaultList.Left = 20;
        _vaultList.Top = 100;
        _vaultList.Width = 780;
        _vaultList.Height = 330;

        _lockAclButton.Left = 20;
        _lockAclButton.Top = 450;
        _lockAclButton.Width = 180;
        _lockAclButton.Text = "Lock ACL";
        _lockAclButton.Click += (_, _) => MessageBox.Show("Use scripts\\enable-vault-acl.ps1 as admin for ACL locking.");

        _unlockAclButton.Left = 220;
        _unlockAclButton.Top = 450;
        _unlockAclButton.Width = 180;
        _unlockAclButton.Text = "Unlock ACL";
        _unlockAclButton.Click += (_, _) => MessageBox.Show("Unlock workflow should restore explicit admin/user permissions safely.");

        Controls.Add(_statusLabel);
        Controls.Add(_vaultPathBox);
        Controls.Add(_addVaultButton);
        Controls.Add(_vaultList);
        Controls.Add(_lockAclButton);
        Controls.Add(_unlockAclButton);
    }

    private void AddVault()
    {
        var rule = new VaultRule
        {
            Id = "VAULT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
            Path = _vaultPathBox.Text.Trim(),
            ProtectDelete = true,
            ProtectWrite = true,
            ProtectRename = true,
            ProtectOverwrite = true,
            AllowRead = true,
            Enabled = true
        };

        _vaultList.Items.Add($"{rule.Id} | {rule.Path} | Write/Delete/Rename protected");
    }

    private void ShowAdminStatus()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        bool isAdmin = principal.IsInRole(WindowsBuiltInRole.Administrator);
        _statusLabel.Text = isAdmin ? "Running as Administrator" : "Not running as Administrator";
    }
}

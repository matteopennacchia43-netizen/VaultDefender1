using System.Text.Json;
using VaultDefender.Shared.Models;

namespace VaultDefender.Service;

public class RuleManager
{
    private readonly ILogger<RuleManager> _logger;
    public List<VaultRule> Rules { get; private set; } = new();

    public RuleManager(ILogger<RuleManager> logger)
    {
        _logger = logger;
    }

    public void LoadRules()
    {
        string configPath = Path.Combine(AppContext.BaseDirectory, "config", "vault-rules.json");
        _logger.LogInformation("Rule loading placeholder. Expected path: {path}", configPath);
    }
}

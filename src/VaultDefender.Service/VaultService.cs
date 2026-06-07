namespace VaultDefender.Service;

public class VaultService : BackgroundService
{
    private readonly ILogger<VaultService> _logger;
    private readonly RuleManager _rules;

    public VaultService(ILogger<VaultService> logger, RuleManager rules)
    {
        _logger = logger;
        _rules = rules;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("VaultDefender Service started.");
        _rules.LoadRules();

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("VaultDefender heartbeat at {time}", DateTimeOffset.Now);
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}

using VaultDefender.Service;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "VaultDefender Service";
});

builder.Services.AddHostedService<VaultService>();
builder.Services.AddSingleton<RuleManager>();
builder.Services.AddSingleton<ProcessTrustManager>();
builder.Services.AddSingleton<DriverBridge>();

IHost host = builder.Build();
host.Run();

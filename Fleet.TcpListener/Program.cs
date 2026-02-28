using Fleet.TcpListener;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<TeltonikaTcpService>();

var host = builder.Build();
host.Run();
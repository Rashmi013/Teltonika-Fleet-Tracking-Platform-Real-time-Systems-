using Fleet.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<DbBatchWorker>();
builder.Services.AddHostedService<GeofenceWorker>();

var host = builder.Build();
host.Run();
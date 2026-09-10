using MercadoMultiverso.Stock.Application;
using MercadoMultiverso.Stock.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

var host = builder.Build();

host.Run();
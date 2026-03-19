using MassiveCustomCcc;
using MassiveCustomCcc.Application;
using MassiveCustomCcc.Application.Interfaces;
using MassiveCustomCcc.Domain.Interfaces;
using MassiveCustomCcc.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

// Application
builder.Services.AddScoped<IProcessTriggerOrch, ProcessTriggerOrch>();
builder.Services.AddScoped<IProcessRunConsoleOrch, ProcessRunConsole>();
builder.Services.AddScoped<IProcessLogGeneral, ProcessLogGeneral>();
builder.Services.AddScoped<IAddressValidator, AddressValidator>();

// Infrastructure
builder.Services.AddScoped<IStatusReader, StatusReader>();
builder.Services.AddScoped<IUserFileReader, XlsxUserFileReader>();
builder.Services.AddScoped<ICommunicationReader, CommunicationReader>();
builder.Services.AddScoped<ICommunicationWriter, CommunicationWriter>();
builder.Services.AddScoped<ILoggerWriter, LoggerWriter>();
builder.Services.AddScoped<IAddressReader, AddressReader>();
builder.Services.AddHttpClient<IGetTokenEva, GetTokenEva>();
builder.Services.AddHttpClient<IApiEva, ApiEva>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

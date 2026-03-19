using manage_scale_funtions.Service;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using template_data_net9.Application;
using template_data_net9.Application.Contracts;
using template_data_net9.Business;
using template_data_net9.Business.Contracts;
using template_data_net9.Data;
using template_data_net9.Data.Contracts;
using template_data_net9.Middlewares;
using template_data_net9.Service;
using template_data_net9.Service.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IHandler, Handler>();
builder.Services.AddTransient<IRepository, Repository>();
builder.Services.AddTransient<IBusinessLogic, BusinessLogic>();


builder.Services.AddTransient<IClient>(sp =>
{
    var generateToken = new GenerateToken(new HttpClient());
    var dbContext = sp.GetRequiredService<ContextMain>();
    return new Client(new HttpClient(), generateToken);
});

builder.Services.AddTransient<IBusinessLogic>(sp =>
{
    var handler = sp.GetRequiredService<IHandler>();
    var client = sp.GetRequiredService<IClient>();
    return new BusinessLogic(handler, client);
});

// si la conexion es postgres cambiar UseSqlServer a UseNpgsql
builder.Services.AddDbContext<ContextMain>(options => options.UseSqlServer(Environment.GetEnvironmentVariable("DataSource") ?? ""));

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = "v1",
        Title = "Template net9",
        Description = "crud",
    });
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

//GlobalExceptionHandler 
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();

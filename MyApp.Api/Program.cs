
using MyApp.Application;
using MyApp.Application.Mappings;
using MyApp.Infrastructure;
using Serilog;
using System;

var builder = WebApplication.CreateBuilder(args);

//add serilog 
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();
Log.Information("Serilog is working!");
builder.Host.UseSerilog();

//automapper registering
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// Add services to the container.
builder.Services.AddControllers();


//register services of application
builder.Services.AddApplication();

//register services from infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

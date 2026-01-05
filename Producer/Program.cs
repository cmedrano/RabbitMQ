using Microsoft.Extensions.Options;
using Producer.IService;
using Producer.RabbitMQ;
using Producer.Service;
using Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Services
builder.Services.AddSingleton<IMessagingRabbitMQService, MessagingRabbitMQService>();


// RabbitMQ
builder.Services.Configure<RabbitMqSettingsProducer>(
builder.Configuration.GetSection("RabbitMQProducer"));

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<RabbitMqSettingsProducer>>().Value);

builder.Services.AddSingleton<RabbitMQProducer>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.MapOpenApi();
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

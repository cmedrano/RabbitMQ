using Consumer;
using Consumer.IServices;
using Consumer.RabbitMQ;
using Consumer.Services;
using Microsoft.Extensions.Options;
using Shared.Models;

var builder = Host.CreateApplicationBuilder(args);

// Worker
builder.Services.AddHostedService<Worker>();

// Services RabbitMQ
builder.Services.AddScoped<IRabbitMQConsumerService, RabbitMQConsumerService>();

// RabbitMQ Configuration
builder.Services.Configure<RabbitMqSettingsConsumer>(
    builder.Configuration.GetSection("RabbitMQConsumers"));

builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<RabbitMqSettingsConsumer>>().Value);

builder.Services.AddSingleton<RabbitMQConnectionFactory>();

var host = builder.Build();
host.Run();

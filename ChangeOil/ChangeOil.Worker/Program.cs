using ChangeOil.Common.Services.Configuration;
using ChangeOil.Worker.Services;

// All configuration comes from the .env file in the repository root (or from docker-compose.yml inside a container).
EnvFileLoader.Load();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(RabbitMqSettings.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddHostedService<EmailConsumerService>();

await builder.Build().RunAsync();

using Quest.TelegramBot;
using Quest.TelegramBot.Interfaces;
using Quest.TelegramBot.RegistrationUtilities;
using Quest.TelegramBot.Services;
using Telegram.Bot.Polling;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddTransient<IUpdateParser, UpdateParser>();

builder.Services.AddTransient<IUpdateHandler, Receiver>();

builder.Services.AddTelegramBot(builder.Configuration);
builder.Services.AddHostedService<ServiceWorker>();

// Add Scoped services
// Add DBContext

var app = builder.Build();
await app.RunAsync();
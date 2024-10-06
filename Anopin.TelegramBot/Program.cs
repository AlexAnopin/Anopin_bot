using Anopin.TelegramBot;
using Anopin.TelegramBot.Database;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Repositories;
using Anopin.TelegramBot.Interfaces;
using Anopin.TelegramBot.RegistrationUtilities;
using Anopin.TelegramBot.Services;
using Anopin.TelegramBot.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot.Polling;

var builder = Host.CreateApplicationBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<DatabaseContext>(opt => opt.UseSqlite(connectionString));

builder.Services.AddScoped<IBotInfoHolder, BotInfo>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICalculationRepository, CalculationRepository>();
builder.Services.AddScoped<IUpdateHandler, Receiver>();
builder.Services.AddScoped<IUpdateParser, UpdateParser>();
builder.Services.AddScoped<IMarkdownEscape, MarkdownEscape>();

builder.Services.AddTelegramBot(builder.Configuration);
builder.Services.AddHostedService<ServiceWorker>();

var app = builder.Build();
await app.RunAsync();
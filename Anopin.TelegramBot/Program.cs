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
Console.WriteLine(connectionString);
builder.Services.AddDbContext<DatabaseContext>(opt => opt.UseNpgsql(connectionString));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICalculationRepository, CalculationRepository>();
builder.Services.AddScoped<IAnalysisRepository, AnalysisRepository>();
builder.Services.AddScoped<ICalculationHistoryRepository, CalculationHistoryRepository>();

builder.Services.AddBotCommands();
builder.Services.AddTelegramBot(builder.Configuration);

builder.Services.AddScoped<IChatListenerFactory, ChatListenerFactory>();
builder.Services.AddScoped<IBotInfoHolder, BotInfo>();
builder.Services.AddScoped<IUpdateParser, UpdateParser>();
builder.Services.AddScoped<IMarkdownEscape, MarkdownEscape>();
builder.Services.AddScoped<IUpdateHandler, Receiver>();

builder.Services.AddHttpClient();
builder.Services.AddHostedService<ServiceWorker>();

var app = builder.Build();
await app.RunAsync();
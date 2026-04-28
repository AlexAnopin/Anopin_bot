using Anopin.TelegramBot.Bot.RegistrationUtilities;
using Anopin.TelegramBot.Database;
using Anopin.TelegramBot.Matrix;
using Anopin.TelegramBot.UseCases;
using Anopin.TelegramBot.Web.Utilities;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// System & backend
builder.Services.AddHttpClient();
builder.Services.AddWindowsService();

// WebApplication
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddEndpointsApiExplorer();

// Database
builder.Services.RegisterDatabase(builder.Configuration);
builder.Services.RegisterDatabaseForIdentity(builder.Configuration);

// Telegram.Bot
builder.Services.AddTelegramBot(builder.Configuration);

builder.Services.AddMaxBot(builder.Configuration);

// Matrix backend
builder.Services.AddMatrixServices();

builder.Services.AddUseCases();

// Add logging
builder.Services.AddSerilog(builder.Configuration);

// Web
builder.Services.AddRoles();

var app = builder.Build();

await app.InitializeRolesAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSerilogRequestLogging();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

await app.RunAsync();
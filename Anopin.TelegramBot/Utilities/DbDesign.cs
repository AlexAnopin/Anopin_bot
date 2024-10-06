using System.Data;
using Anopin.TelegramBot.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Anopin.TelegramBot.Utilities;

public class DbDesign : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>();
        options.UseSqlite("Data Source=chat-bot.database;Cache=Shared");
        return new DatabaseContext(options.Options);
    }
}
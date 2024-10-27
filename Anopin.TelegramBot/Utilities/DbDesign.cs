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
        options.UseNpgsql("Host=192.168.31.162;Port=5432;Userid=anopinbotuser;Password=6LGyXq;Database=anopin.bot");
        return new DatabaseContext(options.Options);
    }
}
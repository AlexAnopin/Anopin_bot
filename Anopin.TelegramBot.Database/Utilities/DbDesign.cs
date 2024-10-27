using Anopin.TelegramBot.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Anopin.TelegramBot.Database.Utilities;

/// <summary>
/// Класс используется для команды ef core только!
/// </summary>
internal sealed class DbDesign : DbDesignOf<DatabaseContext>,
    IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var options = CreateOptionsBuilder();
        return new DatabaseContext(options.Options);
    }

    protected override string? GetConnectionString(IConfigurationRoot configurationRoot) =>
        configurationRoot.GetConnectionString("Default");
}

internal sealed class DbDesignIdentity : DbDesignOf<ApplicationDbContext>,
    IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = CreateOptionsBuilder();
        return new ApplicationDbContext(options.Options);
    }

    protected override string? GetConnectionString(IConfigurationRoot configurationRoot) =>
        configurationRoot.GetConnectionString("Auth");
}

internal abstract class DbDesignOf<T> where T : DbContext
{
    protected virtual DbContextOptionsBuilder<T> CreateOptionsBuilder()
    {
        var config = GetConfig();
        var options = new DbContextOptionsBuilder<T>();
        options.UseNpgsql(connectionString: GetConnectionString(config));
        return options;
    }

    protected abstract string? GetConnectionString(IConfigurationRoot configurationRoot);

    protected virtual IConfigurationRoot GetConfig()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json")
            .Build();


        return config;
    }
}
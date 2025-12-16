using Anopin.TelegramBot.Database.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

public abstract class RepositoryBase<T>(DbContext dbContext) : IRepository<T>
    where T : class, IEntry
{
    public IQueryable<T> Query() => dbContext.Set<T>().AsQueryable();

    protected async ValueTask<T?> Find(long id, CancellationToken cancellationToken) =>
        await dbContext.Set<T>().FindAsync([id], cancellationToken);

    public virtual async Task<IEnumerable<T>> GetAsync(CancellationToken cancellationToken) =>
        await Query().ToListAsync(cancellationToken);

    public virtual async Task<T?> GetAsync(long byId, CancellationToken cancellationToken) =>
        await Find(byId, cancellationToken);

    public async Task<T> AddAsync(T entry, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Set<T>().AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.Entity;
    }

    public async Task AddRangeAsync(IEnumerable<T> entries, CancellationToken cancellationToken = default)
    {
        await dbContext.Set<T>().AddRangeAsync(entries, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(T entry, CancellationToken cancellationToken)
    {
        dbContext.Set<T>().Update(entry);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public virtual async Task<bool> DeleteAsync(long byId, CancellationToken cancellationToken)
    {
        var entity = await Find(byId, cancellationToken);
        if (entity == null)
            return true;

        dbContext.Set<T>().Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
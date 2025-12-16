namespace Anopin.TelegramBot.Database.Interfaces;

public interface IRepository<TEntry>
    where TEntry : IEntry
{
    
    IQueryable<TEntry> Query();
    
    /// <summary>
    /// Получить все строки
    /// <remarks>
    /// Аналогично следующему запросу:
    /// 
    /// SELECT * from entry_table;
    /// </remarks>
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<TEntry>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получить запись по ID
    /// <remarks>
    /// Аналогично следующему SQL-запросу:
    /// 
    /// SELECT * from entry_table where `id` = @id;
    /// </remarks>
    /// </summary>
    /// <param name="byId">Идентификатор записи</param>
    /// <returns>Если запись с таким Id не найдена, возвращает null</returns>
    Task<TEntry?> GetAsync(long byId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавить новую запись
    /// <remarks>
    /// Аналогично следующему SQL-запросу:
    /// 
    /// INSERT INTO entry_table (column1, column2, column3, ...) VALUES (value1, value2, value3, ...);
    /// 
    /// В таком случае, ID записи должен быть 0
    /// </remarks>
    /// </summary>
    /// <param name="entry"></param>
    /// <returns>Созданный TEntry</returns>
    Task<TEntry> AddAsync(TEntry entry, CancellationToken cancellationToken = default);


    Task AddRangeAsync(IEnumerable<TEntry> entries, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Обновить существующую запись
    /// <remarks>
    /// Аналогично следующему SQL-запросу:
    /// 
    /// UPDATE entry_table SET column1 = @entry.value1, column2 = @entry.value2 ... WHERE `id` = @entry.id;
    /// 
    /// В таком случае, ID должен быть уже существовать в таблице
    /// </remarks>
    /// </summary>
    /// <param name="entry"></param>
    /// <returns>Обновленный TEntry или null если такой записи не существует</returns>
    Task UpdateAsync(TEntry entry, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удалить запись по ID
    /// <remarks>
    /// Аналогично следующему SQL-запросу:
    ///
    /// DELETE FROM entry_table WHERE `id` = @id;
    /// 
    /// </remarks>
    /// </summary>
    /// <param name="byId">Существует id записи</param>
    /// <returns>true - если запись удалена успешно</returns>
    Task<bool> DeleteAsync(long byId, CancellationToken cancellationToken = default);
}
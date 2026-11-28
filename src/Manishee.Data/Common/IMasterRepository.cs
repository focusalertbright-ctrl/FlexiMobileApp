using Manishee.Domain.Masters;

namespace Manishee.Data.Common;

/// <summary>Data access every code+name master provides (used by MasterServiceBase).</summary>
public interface IMasterRepository<TEntity> where TEntity : class, IMasterEntity
{
    Task<IReadOnlyList<MasterListItem>> ListAsync(string? search, MasterSearchField field, CancellationToken ct = default);
    Task<TEntity?> GetAsync(int id, CancellationToken ct = default);

    /// <summary>The module's "...Exists" SP: true when another row (id &lt;&gt; excludeId) has this name.</summary>
    Task<bool> NameExistsAsync(string name, int excludeId, CancellationToken ct = default);

    /// <summary>The module's "...ExistsCode" SP.</summary>
    Task<bool> CodeExistsAsync(string code, int excludeId, CancellationToken ct = default);

    /// <summary>The module's Insert SP. Returns the new id, or 0 when the SP skipped the insert (name exists).</summary>
    Task<int> InsertAsync(TEntity entity, int userId, DateTime now, CancellationToken ct = default);

    /// <summary>The module's Update SP. Returns its @status (1 = success).</summary>
    Task<int> UpdateAsync(TEntity entity, int userId, DateTime now, CancellationToken ct = default);

    /// <summary>Returns the number of rows deleted.</summary>
    Task<int> DeleteAsync(int id, CancellationToken ct = default);
}

namespace Sets
{
    public interface ISetRepository
    {
        Task<Set> AddAsync(Set set, CancellationToken ct = default);
        Task<Set?> GetByIdAsync(Guid setId, Guid userId, CancellationToken ct = default);
        Task<Set?> GetByIdForUpdateAsync(Guid setId, Guid userId, CancellationToken ct = default);
        Task<IReadOnlyList<Set>> GetAllAsync(int page, int pageSize, Guid userId, CancellationToken ct = default);
        Task UpdateAsync(Set set, CancellationToken ct = default);
        Task<bool> DeleteAsync(Set set, CancellationToken ct = default);
    }
}
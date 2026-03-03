namespace HospitalManagementQueryable.Interfaces.IRepositries
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task DeleteAsync(T Entity);
        Task UpdateAsync (T Entity);
        Task CreateAsync(T Entity)  ;
        IQueryable<T> Query();

    }
}

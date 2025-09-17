namespace CRUDGenericRepositorySimple.Repository
{
    public interface IGenericRepository<T> where T : class
    {
        //Create
        Task<T> AddAsync(T entity);
        //Get Record By Id
        Task<T> GetByIdAsync(int id);
        //Get List Of Data
        Task<IEnumerable<T>> GetAllAsync();
        //Update
        Task<T> UpdateAsync(T entity);
        //Delete
        Task<bool> DeleteAsync(int id);
    }
}

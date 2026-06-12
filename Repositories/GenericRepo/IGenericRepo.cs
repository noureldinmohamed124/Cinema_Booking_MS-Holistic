namespace Cinema_Booking_MS___Holistic.Repositories.GenericRepo
{
    public interface IGenericRepo<T>
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task CreateAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveChangesAsync();
    }
}

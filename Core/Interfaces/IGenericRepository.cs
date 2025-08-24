namespace Core.Interfaces
{
    public interface IGenericRepository <T> where T : class
    {
        // IEnumerable: return a collection of items list/array 
        IEnumerable<T> GetAll();
        // we specify the Id as a Guid type same as in the entity 
        T GetById(Guid id);
        void Insert(T entity);
        void Update(T entity);
        void Delete(Guid id);

    }
}

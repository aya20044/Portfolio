using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class GenericRepository <T> : IGenericRepository <T> where T: class
    {
        private readonly AppDbContext _appDbContext;
        private DbSet<T> _table = null;
        public GenericRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _table = _appDbContext.Set<T>();
        }
        
        public IEnumerable<T> GetAll()
        {
            return _table.ToList();
        }

        public T GetById(Guid id)
        {
            return _table.Find(id);   // search in the table based on the primary key

        }

        public void Insert(T entity)
        {
            _table.Add(entity);
        }

        public void Update(T entity)
        {
            // Attach the entity to the DbSet so that EF Core starts tracking it
            _table.Attach(entity);
            // Mark the entire entity as Modified so EF Core knows it should be updated in the database
            _appDbContext.Entry(entity).State = EntityState.Modified;
        }
        public void Delete(Guid id)
        {
            T existing = GetById(id); // this goes to the correct table because of T
            _table.Remove(existing);
        }
    }
}

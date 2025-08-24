using Core.Interfaces;
using Infrastructure.Repository;

namespace Infrastructure.UnitOfWork
{
    public class UnitOfWork<T> : IUnitOfWork<T> where T : class
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;

        }
        private IGenericRepository<T> _entity;
        public IGenericRepository<T> Entity
        {
            get
            {
                // Using lazy initialization with null-coalescing operator (??):
                // - The first time we access OwnerRepository, _ownerRepository is null,
                //   so a new GenericRepository<Owner> instance is created with the DbContext.
                // - Next calls will return the same _ownerRepository instance instead of creating a new one.
                // - This improves performance and ensures we always work with the same repository object.
                return _entity ?? new GenericRepository<T>(_context);


    }
}
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}

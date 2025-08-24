namespace Core.Interfaces
{
    public interface IUnitOfWork<T> where T : class
    {
        IGenericRepository<T> Entity { get; }

        void Save();
    }
}
// Unit Of Work : Maintains a list of objects affected by a business transaction
// and coordinates the writing out of changes.
/* 
Goal of Unit Of Work

* To **manage and coordinate multiple Repositories** (each for a specific table/entity).
* To ensure that **all repositories share the same DbContext**.
* To make sure that **all changes across multiple entities are saved together in one transaction**.

 The Problem Without Unit Of Work

* If you use **only Generic Repositories**, every repository might:

  * Call `SaveChanges()` individually → results in **multiple database calls**.
  * Use **different DbContext instances** → no guarantee that changes across tables will be consistent.

Example issue:

```csharp
var product = productRepo.GetById(productId);
product.Quantity -= order.Quantity;
orderRepo.Insert(order);

// ❌ Need to call productRepo.Save() and orderRepo.Save() separately
```

This means two different save operations → no transaction consistency.

Solution with Unit Of Work

* Unit Of Work holds **one shared DbContext**.
* Each Repository is accessed through Unit Of Work.
* You call `Save()` **once** at the end → ensuring atomicity.

```csharp
using (var uow = new UnitOfWork(context))
{
    var product = uow.Products.GetById(productId);
    product.Quantity -= order.Quantity;

    uow.Orders.Insert(order);

    uow.Save(); //Both saved together in one transaction
}
```
Recommended Structure

### Interface

```csharp
public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Order> Orders { get; }
    int Save();
}
```

### Implementation

```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IGenericRepository<Product> Products { get; private set; }
    public IGenericRepository<Order> Orders { get; private set; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Products = new GenericRepository<Product>(_context);
        Orders = new GenericRepository<Order>(_context);
    }

    public int Save()
    {
        return _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
```

1. **Consistency** → All changes across multiple tables are saved together.
2. **Control** → Developer decides when to call `Save()`.
3. **Performance** → Fewer DB round trips.
4. **Clean Code** → Centralized transaction management.

 Common Mistakes

* Creating a **new DbContext for each repository** → breaks the Unit Of Work purpose.
* Calling `SaveChanges()` inside every repository → duplicates DB calls and removes transactional consistency.
* Not disposing the DbContext properly → memory leaks.

 **Summary:**
Unit Of Work acts as a **transaction manager** that ensures multiple repositories work together with the same DbContext and that changes are saved atomically in one call.

 */
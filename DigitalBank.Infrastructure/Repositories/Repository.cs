using DigitalBank.Domain.Repositories;
using DigitalBank.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalBank.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _db;

        public Repository(AppDbContext db) => _db = db;

        public virtual T? GetById(int id) => _db.Set<T>().Find(id);

        public List<T> GetAll() => _db.Set<T>().ToList();

        public void Add(T entity) => _db.Set<T>().Add(entity);

        public void Update(T entity) => _db.Set<T>().Update(entity);

        public void Delete(T entity) => _db.Set<T>().Remove(entity);

        public void SaveChanges() => _db.SaveChanges();
    }
}

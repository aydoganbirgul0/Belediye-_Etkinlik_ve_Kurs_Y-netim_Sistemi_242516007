using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Belediye__Etkinlik_ve_Kurs_Yönetim_Sistemi.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public List<T> GetAll() 
        {
            return _dbSet.ToList();
        }
        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public List<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }
        public void Add(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }
        public void Update(T entity)
        {

            _dbSet.Update(entity);
            _context.SaveChanges();
        }
        public void Delete(T entity) 
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }

    }
}

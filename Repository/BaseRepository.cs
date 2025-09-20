using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class BaseRepository<T> where T : class
    {

        SchoolDbContext _dbcontext;


        public BaseRepository(SchoolDbContext dbContext) 
        {
             _dbcontext = dbContext;
        }
        public IQueryable<T> GetAll()
        {
            return _dbcontext.Set<T>();
        }

        public IQueryable<T> GetByCondition(Expression<Func<T , bool>> expression)
        {
            return _dbcontext.Set<T>().Where(expression);
            
        }

        public void Create(T entity)
        {
            _dbcontext.Set<T>().Add(entity);
        }

        public void Update(T entity)
        {
            _dbcontext.Set<T>().Update(entity);
        }
        public void Delete(T entity)
        {
            _dbcontext.Set<T>().Remove(entity);
        }

        
    }
}

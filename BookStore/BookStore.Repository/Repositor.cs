using BookStore.Data;
using BookStore.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Repository
{
    public class Repositor<T> : IReposiotry<T> where T : BaseModel
    {
        private readonly BookStoreContext context;
        DbSet<T> Set;

        public Repositor(BookStoreContext _Context)
        {
            context = _Context;
            Set = context.Set<T>();//table 
        }

        //with no tracking
        public async Task Add(T item)
        {
            Set.Attach(item);//tracking
            await Set.AddAsync(item);
        }

        public async Task Delete(int id)
        {
            //update using Soft delete
            T obj=  await  Get(o => o.Id == id);
            Set.Attach(obj);
            obj.IsDeleted = true;

        }

        public async Task<T> Get(Expression<Func<T, bool>> predicate, string includes = "")
        {
            var query = Set.Where(o => o.IsDeleted == false);
            if (includes == "")
                return await query.FirstOrDefaultAsync(predicate);
            else
                return await query.Include(includes).FirstOrDefaultAsync(predicate);

        }

        public async Task<IEnumerable<T>> GetAllAsync(string Includes = "", int pageNo = 1, int pageSize = 10)
        {
            int NoOfSkip = (pageNo - 1)*pageSize;
            var query = Set.Where(o => o.IsDeleted == false);

            if (Includes == "")
            {
                return await query.Skip(NoOfSkip).Take(pageSize).ToListAsync();
            }
            return await query.Include(Includes).Skip(NoOfSkip).Take(pageSize).ToListAsync();

        }
        
      

        public void Update(T item)
        {
            Set.Attach(item);
            Set.Update(item);

        }
    }
}

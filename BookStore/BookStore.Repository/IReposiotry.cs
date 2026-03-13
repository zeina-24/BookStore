using BookStore.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Repository
{
    public interface IReposiotry<T> where T:BaseModel
    {
        //CRU
        Task<IEnumerable<T>> GetAllAsync(string Includes="",int pageNo=1,int pageSize=10);

        Task<T> Get(Expression<Func<T,bool>> predicate,string includes ="");//find by id -title- pricep - date

        Task Add(T item);

        void Update(T item);

        Task Delete(int id);

        
    }
}

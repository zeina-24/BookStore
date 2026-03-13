using Microsoft.EntityFrameworkCore;
using BookStore.Model;

namespace BookStore.Data
{
    public  class BookStoreContext:DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }

        public BookStoreContext(DbContextOptions<BookStoreContext> options):base(options)
        {
            
        }
    }
}

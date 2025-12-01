using Home_Fashion.Models;
using Microsoft.EntityFrameworkCore;

namespace Home_Fashion.Data
{
    public class StoreContext: DbContext
    {
       public StoreContext(DbContextOptions<StoreContext>options):base(options) { }
   public DbSet<CategoryModel> categories => Set<CategoryModel>();
     public DbSet<productModel> products => Set<productModel>();
        public DbSet<userModel> users => Set<userModel>();
        public DbSet<OrderModel> orders => Set<OrderModel>();


    }
}

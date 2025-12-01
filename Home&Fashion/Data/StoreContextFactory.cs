using Home_Fashion.Data;
using Microsoft.EntityFrameworkCore;

namespace Home_Fashion.Data
{
    public class StoreContextFactory
    {
        //private const string ConnectionString = "Server=Srv2\\pupils;DataBase=apiStore;Integrated Security=SSPI;" +
        private const string ConnectionString = "Server=DESKTOP-PKVNNGR;DataBase=apiStore;Integrated Security=SSPI;" +

    "Persist Security Info=False;TrustServerCertificate=true";

        public static StoreContext CreateContext()
        {
            var optionsBuilder=new DbContextOptionsBuilder<StoreContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new StoreContext(optionsBuilder.Options);
        }
    }
}

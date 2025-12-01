using Microsoft.EntityFrameworkCore;

namespace WebApplication4
{

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddControllers();
            builder.Services.AddDbContext<OrdersContext>(options => options.UseMySql(connectionString,
                                                                                    new MySqlServerVersion(new Version(8, 0, 40)),
                                                                                    mysqlOptions => mysqlOptions.EnableRetryOnFailure()
                                                                                    ));

            var app = builder.Build();

            app.MapControllers();
            app.MapGet("/", (OrdersContext db) => db.orders.ToList());
            
            app.Run();
        }
    }
}

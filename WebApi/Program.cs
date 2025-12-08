using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess;
using OrderService.WebApi;
using Refit;

namespace OrderService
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
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
            builder.Services.AddScoped<IValidator<Order>, OrderValidator>();
            builder.Services.AddRefitClient<IPaymentApiClient>().ConfigureHttpClient(c => c.BaseAddress = new Uri("http://localhost:5070/"));
            builder.Services.AddSingleton<ProducerService>();

            var app = builder.Build();

            app.MapControllers();
            app.MapGet("/", (OrdersContext db) => db.orders.ToList());
            
            app.Run();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using OrderService.WebApi;

namespace OrderService.DataAccess
{
    public class OrdersContext : DbContext
    {
        public DbSet<Order> orders => Set<Order>();
        public OrdersContext(DbContextOptions<OrdersContext> options) : base(options) => Database.EnsureCreated();
    }
}

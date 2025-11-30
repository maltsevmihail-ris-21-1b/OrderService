using Microsoft.EntityFrameworkCore;

namespace WebApplication4
{
    public class OrdersContext : DbContext
    {
        public DbSet<Order> orders => Set<Order>();
        public OrdersContext(DbContextOptions<OrdersContext> options) : base(options) => Database.EnsureCreated();
    }
}

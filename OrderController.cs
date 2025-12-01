using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplication4
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        OrdersContext ordersdb;
        public OrderController(OrdersContext ordersdb)
        {
            this.ordersdb = ordersdb;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody]Order ordeR)
        {

            var order = new Order { amount      =ordeR.amount, 
                                    phoneNumber =ordeR.phoneNumber,
                                    price       =ordeR.price,productId=15, 
                                    emailClient =ordeR.emailClient};

            await ordersdb.orders.AddAsync(order);
            await ordersdb.SaveChangesAsync();
            return Ok(ordersdb);
        }
        [HttpGet("{Id:long}")]
        public async Task<ActionResult<Order>> GetOrderById(long Id)
        {
            var order = await ordersdb.orders.FindAsync(Id);
            if (order == null)
            {
                return NotFound();
            }
            return order;
        }
        [HttpDelete("{Id:long}")]
        public async Task<IActionResult> DeleteTodoItem(long Id)
        {
            var todoItem = await ordersdb.orders.FindAsync(Id);
            if (todoItem == null)
            {
                return NotFound();
            }

            ordersdb.orders.Remove(todoItem);
            await ordersdb.SaveChangesAsync();

            return NoContent();
        }
    }
}

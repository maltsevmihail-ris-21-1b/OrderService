using Microsoft.AspNetCore.Mvc;

namespace WebApplication4
{
    [ApiController]
    [Route("order")]
    public class OrderController : ControllerBase
    {
        OrdersContext ordersdb;
        public OrderController(OrdersContext ordersdb)
        {
            this.ordersdb = ordersdb;
        }
        [HttpPost]
        public IActionResult CreateOrder([FromBody]Order ordeR)
        {

            var order = new Order { amount      =ordeR.amount, 
                                    phoneNumber =ordeR.phoneNumber,
                                    price       =ordeR.price,productId=15, 
                                    emailClient =ordeR.emailClient};

            ordersdb.orders.Add(order);
            ordersdb.SaveChanges();
            return Ok(ordersdb);
        }
        [HttpGet]
        public IActionResult GetOrderById([FromQuery]int orderId)
        {
            var order = ordersdb.orders.FirstOrDefault(x => x.Id == orderId);
            return Ok(order);
        }
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess;

namespace OrderService.WebApi
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController(IMediator mediator) : ControllerBase
    {
        [HttpPost("create")]
        public async Task<ActionResult> CreateOrder([FromBody]Order ordeR)
        {

            var order = new Order { amount      =ordeR.amount, 
                                    phoneNumber =ordeR.phoneNumber,
                                    price       =ordeR.price,
                                    productId   =ordeR.productId, 
                                    emailClient =ordeR.emailClient};
            await mediator.Send(new CreateOrderCommand(order));
            return Ok();
        }
        [HttpGet("{Id:long}")]
        public async Task<ActionResult<Order>> GetOrderById(long Id)
        {
            Object res = await mediator.Send(new OrderQueryById(Id));
            if (res is string)
            {
                return NotFound();
            }
            return (Order)res;
        }
        [HttpDelete("{Id:long}")]
        public async Task<ActionResult<string>> DeleteTodoItem(long Id)
        {
            var res = await mediator.Send(new DeleteOrderByIdCommand(Id));
            if (res.Value == "Ok") return Ok(res);
            return BadRequest(res);
        }
    }
}

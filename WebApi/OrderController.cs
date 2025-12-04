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
        public async Task<ActionResult<string>> CreateOrder([FromBody]Order ordeR)
        {
            var res = await mediator.Send(new CreateOrderCommand(ordeR));
            if (res is string) return BadRequest(res);
            return Ok(((Order)res).Id);
        }


        [HttpGet("{Id:long}")]
        public async Task<ActionResult<Order>> GetOrderById(long Id)
        {
            Object res = await mediator.Send(new OrderQueryById(Id));
            if (res is string)
            {
                return NotFound();
            }
            return Ok((Order)res);
        }


        [HttpDelete("{Id:long}")]
        public async Task<ActionResult<string>> DeleteTodoItem(long Id)
        {
            var res = await mediator.Send(new DeleteOrderByIdCommand(Id));
            if (res.Value == "Ok") return Ok("Order successfully deleted");
            return BadRequest(res);
        }
    }

}

using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess;

namespace OrderService.WebApi
{
    public sealed record class OrderQueryById(long Id) : IRequest<Object>;
    public class OrderQueryByIdHandler(OrdersContext dbContext) : IRequestHandler<OrderQueryById, Object>
    {
        public async Task<Object> Handle(OrderQueryById request, CancellationToken ct)
        {
            Object? ord = await dbContext.orders.FindAsync(request.Id, ct);
            if (ord is null) return $"Order with Id:{request.Id} not found!";
            return ord;
        }
    }

    public sealed record class CreateOrderCommand(Order ord) : IRequest<Object>;
    public class CreateOrderHandler(OrdersContext dbContext, IValidator<Order> validator) : IRequestHandler<CreateOrderCommand, Object>
    {
        public async Task<Object> Handle(CreateOrderCommand request, CancellationToken ct)
        {
            var validationResult = await validator.ValidateAsync(request.ord, ct);
            if (!validationResult.IsValid)
                return validationResult.ToString();
            var entity = request.ord;
            await dbContext.orders.AddAsync(entity, ct);
            await dbContext.SaveChangesAsync(ct);
            return entity;
        }
    }

    public sealed record class DeleteOrderByIdCommand(long Id) : IRequest<ActionResult<string>>;
    public class DeleteOrderByIdHandler(OrdersContext dbContext) : IRequestHandler<DeleteOrderByIdCommand, ActionResult<string>>
    {
        public async Task<ActionResult<string>> Handle(DeleteOrderByIdCommand request, CancellationToken ct)
        {
            Order? entity = await dbContext.orders.FindAsync(request.Id, ct);
            
            if (entity is null)
                return $"Order with Id:{request.Id} not found!";

            dbContext.Remove(entity);
            await dbContext.SaveChangesAsync(ct);
            return "Ok";
        }
    }
}

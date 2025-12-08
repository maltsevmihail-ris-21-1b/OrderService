using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using OrderService.DataAccess;

namespace OrderService.WebApi
{
    public sealed record class OrderQueryById(long Id) : IRequest<Object>;
    public class OrderQueryByIdHandler(OrdersContext _dbContext) : IRequestHandler<OrderQueryById, Object>
    {
        public async Task<Object> Handle(OrderQueryById request, CancellationToken ct)
        {
            Object? ord = await _dbContext.orders.FindAsync(request.Id, ct);
            if (ord is null) return $"Order with Id:{request.Id} not found!";
            return ord;
        }
    }

    public sealed record class CreateOrderCommand(Order ord) : IRequest<Object>;
    public class CreateOrderHandler(OrdersContext _dbContext, IValidator<Order> _validator, IPaymentApiClient _refitClient, ProducerService _producer) : IRequestHandler<CreateOrderCommand, Object>
    {
        public async Task<Object> Handle(CreateOrderCommand request, CancellationToken ct)
        {
            var validationResult = await _validator.ValidateAsync(request.ord, ct);

            if (!validationResult.IsValid)
                return validationResult.ToString();
            
            var entity = request.ord;
            
            await _dbContext.orders.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);

            await _refitClient.CreateUser(new CreatePaymentRequest { OrderId = entity.Id, Price = entity.price } );

            await _producer.ProduceAsync($"New order has been created!", ct);

            return entity;
        }
    }

    public sealed record class DeleteOrderByIdCommand(long Id) : IRequest<ActionResult<string>>;
    public class DeleteOrderByIdHandler(OrdersContext _dbContext, ProducerService _producer) : IRequestHandler<DeleteOrderByIdCommand, ActionResult<string>>
    {
        public async Task<ActionResult<string>> Handle(DeleteOrderByIdCommand request, CancellationToken ct)
        {
            Order? entity = await _dbContext.orders.FindAsync(request.Id, ct);
            
            if (entity is null)
                return $"Order with Id:{request.Id} not found!";

            _dbContext.Remove(entity);
            await _dbContext.SaveChangesAsync(ct);
            await _producer.ProduceAsync("Your Order has been deleted!",ct);
            return "Ok";
        }
    }
}

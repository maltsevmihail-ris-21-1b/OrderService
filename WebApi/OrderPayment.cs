using Microsoft.AspNetCore.Mvc;
using OrderService.DataAccess;
using Refit;

namespace OrderService.WebApi
{
    public interface IPaymentApiClient
    {
        [Post("/api/payments/create")]
        Task CreateUser(CreatePaymentRequest request);
    }
    public class CreatePaymentRequest
    {
        public long OrderId { get; set; }
        public decimal Price { get; set; }
    }

}

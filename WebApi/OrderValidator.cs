using FluentValidation;
using OrderService.DataAccess;
using System.Text.RegularExpressions;

namespace OrderService.WebApi
{
    public class OrderValidator : AbstractValidator<Order>
    {
        public OrderValidator()
        {
            RuleFor(x => x.amount).NotEmpty().GreaterThan(0).WithMessage("Amount is incorrect");
            RuleFor(x => x.price).NotEmpty().GreaterThan(0).WithMessage("Price is incorrect");
            RuleFor(x => x.phoneNumber).NotEmpty().NotNull().Must(PhoneNumberValidation).WithMessage("Phone number is incorrect");
            RuleFor(x => x.emailClient).NotEmpty().NotNull().Must(EmailValidation).WithMessage("Email is incorrect");
            RuleFor(x => x.productId).NotEmpty().GreaterThan(-1).WithMessage("ProductId is incorrect");
        }

        private bool PhoneNumberValidation(string phoneNumber)
        {
            return new Regex(@"^[\\+]?[0-9]\(?([0-9]{3})\)?([ .-]?)([0-9]{3})\2([0-9]{4})$").IsMatch(phoneNumber);
        }
        private bool EmailValidation(string email)
        {
            return new Regex(@"[^@ \t\r\n]+@[^@ \t\r\n]+\.[^@ \t\r\n]+").IsMatch(email);
        }
    }
}

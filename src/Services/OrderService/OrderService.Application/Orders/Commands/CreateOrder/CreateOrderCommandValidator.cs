using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace OrderService.Application.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {

        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.Items)
            .NotEmpty().WithMessage("An order must contain at least one item.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).NotEmpty();
                //item.RuleFor(i => i.ProductName).NotEmpty().MaximumLength(200);
                //item.RuleFor(i => i.UnitPrice).GreaterThan(0);
                item.RuleFor(i => i.Quantity).InclusiveBetween(1, 100);
            });
        }
    }
}

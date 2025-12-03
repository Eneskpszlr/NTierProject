using FluentValidation;
using Project.Concracts.Models.RequestModels.OrderDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validator.Validators.OrderDetail
{
    public class UpdateOrderDetailRequestModelValidator : AbstractValidator<UpdateOrderDetailRequestModel>
    {
        public UpdateOrderDetailRequestModelValidator()
        {
            RuleFor(x => x.OrderId)
                .NotNull().WithMessage("OrderId boş olamaz.")
                .GreaterThan(0).WithMessage("OrderId geçerli olmalıdır.");

            RuleFor(x => x.ProductId)
                .NotNull().WithMessage("ProductId boş olamaz.")
                .GreaterThan(0).WithMessage("ProductId geçerli olmalıdır.");
        }
    }
}

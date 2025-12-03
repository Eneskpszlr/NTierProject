using FluentValidation;
using Project.Concracts.Models.RequestModels.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validator.Validators.Order
{
    public class UpdateOrderRequestModelValidator : AbstractValidator<UpdateOrderRequestModel>
    {
        public UpdateOrderRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçerli bir id giriniz.");

            RuleFor(x => x.ShippingAddress)
                .NotEmpty().WithMessage("Adres boş olamaz.")
                .MinimumLength(5).WithMessage("Adres en az 5 karakter olmalıdır.")
                .MaximumLength(250).WithMessage("Adres en fazla 250 karakter olabilir.");

            RuleFor(x => x.AppUserId)
                .NotNull().WithMessage("Kullanıcı seçilmelidir.")
                .GreaterThan(0).WithMessage("AppUserId geçerli olmalıdır.");
        }
    }
}

using FluentValidation;
using Project.Concracts.Models.RequestModels.AppUsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validator.Validators.AppUser
{
    public class UpdateAppUserRequestModelValidator : AbstractValidator<UpdateAppUserRequestModel>
    {
        public UpdateAppUserRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçerli bir id giriniz.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Kullanıcı adı boş olamaz.")
                .MaximumLength(50).WithMessage("Kullanıcı adı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Parola boş olamaz.")
                .MinimumLength(8).WithMessage("Parola en az 8 karakter olmalıdır.")
                .Matches("[A-Z]").WithMessage("Parola en az bir büyük harf içermelidir.")
                .Matches("[a-z]").WithMessage("Parola en az bir küçük harf içermelidir.")
                .Matches("[0-9]").WithMessage("Parola en az bir rakam içermelidir.")
                .Matches("[^a-zA-Z0-9]").WithMessage("Parola en az bir özel karakter içermelidir.");
        }
    }
}

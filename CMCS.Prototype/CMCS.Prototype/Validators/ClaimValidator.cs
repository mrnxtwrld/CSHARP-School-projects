using CMCS.Prototype.Models;
using FluentValidation;

namespace CMCS.Prototype.Validators
{
    public class ClaimValidator : AbstractValidator<Claim>
    {
        public ClaimValidator() 
        {
            RuleFor(x => x.ClaimMonth).NotEmpty();
            RuleFor(x => x.Hours).GreaterThanOrEqualTo(0);
            RuleFor(x => x.HourlyRate).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Documents).Must(d => d == null || d.All(doc => doc.Size <= 10 * 1024 * 1024))
                .WithMessage("Each file must be <= 10MB");

        }

    }
}

using Application.DTOs.DailyTask;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateDailyTaskConfigValidator : AbstractValidator<UpdateDailyTaskConfigRequest>
    {
        public UpdateDailyTaskConfigValidator()
        {
            RuleFor(x => x.Target)
                .GreaterThan(0)
                .WithMessage(Constant.Validation.TargetGreaterThanZero);

            RuleFor(x => x.RewardCurrency)
                .GreaterThanOrEqualTo(0)
                .WithMessage(Constant.Validation.RewardCurrencyGreaterThanOrEqualZero);

            RuleFor(x => x.RewardXP)
                .GreaterThanOrEqualTo(0)
                .WithMessage(Constant.Validation.RewardXPGreaterThanOrEqualZero);
        }
    }
}

using Application.DTOs.DailyTask;
using Application.Helpers;
using FluentValidation;

namespace API.FluentValidation
{
    public class UpdateDailyTaskRewardValidator : AbstractValidator<UpdateDailyTaskRewardRequest>
    {
        public UpdateDailyTaskRewardValidator()
        {
            RuleFor(x => x.RewardCurrency)
                .GreaterThanOrEqualTo(0)
                .WithMessage(Constant.Validation.RewardCurrencyGreaterThanOrEqualZero);

            RuleFor(x => x.RewardXP)
                .GreaterThanOrEqualTo(0)
                .WithMessage(Constant.Validation.RewardXPGreaterThanOrEqualZero);
        }
    }
}

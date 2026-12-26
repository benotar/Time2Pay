using FluentValidation;
using Time2Pay.DTO.WorkDays;
using Time2Pay.Shared;
using Time2Pay.Shared.Enums;

namespace Time2Pay.BLL.Validators.WorkDays;

public abstract class WorkdayValidatorBase<TModel> : AbstractValidator<TModel>
    where TModel : IWorkDayModel
{
    protected WorkdayValidatorBase()
    {
        RuleFor(model => model.Date)
            .NotEmpty()
            .WithMessage(Constants.RequiredMessage);

        // FluentValidation’s length validators treat null as valid and skip the check
        RuleFor(model => model.Comment)
            .MaximumLength(Constants.CommentMaxLength)
            .WithMessage(Constants.CommentMaxLengthMessage);

        RuleFor(model => model.DayType)
            .IsInEnum()
            .WithMessage(Constants.DayTypeUnknownMessage)
            .NotEmpty()
            .WithMessage(Constants.DayTypeRequiredMessage);

        When(model => model.DayType == DayType.Work, () =>
            {
                RuleFor(model => model.StartedAt)
                    .NotNull()
                    .WithMessage(Constants.StartTimeRequiredMessage)
                    .TimeOnlyWithoutSeconds();

                RuleFor(model => model.EndedAt)
                    .NotNull()
                    .WithMessage(Constants.EndTimeRequiredMessage)
                    .TimeOnlyWithoutSeconds()
                    .Must((model, endedAt) => endedAt!.Value.ToTimeSpan() - model.StartedAt!.Value.ToTimeSpan() > TimeSpan.Zero)
                    .When(model => model.StartedAt is not null && model.EndedAt is not null, ApplyConditionTo.CurrentValidator)
                    .WithMessage(Constants.EndTimeAfterStartTimeMessage);

                RuleFor(model => model.BreakMinutes)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage(Constants.BreakNotNegativeMessage)
                    .Must((model, breakMinutes) => breakMinutes <= (model.EndedAt!.Value - model.StartedAt!.Value).TotalMinutes)
                    .When(model => model.StartedAt is not null && model.EndedAt is not null, ApplyConditionTo.CurrentValidator)
                    .WithMessage(Constants.BreakWithinShiftMessage);
            })
            .Otherwise(() =>
            {
                RuleFor(model => model.StartedAt)
                    .Null()
                    .WithMessage(Constants.StartTimeNotAllowedMessage);

                RuleFor(model => model.EndedAt)
                    .Null()
                    .WithMessage(Constants.EndTimeNotAllowedMessage);

                RuleFor(model => model.BreakMinutes)
                    .Equal(0)
                    .WithMessage(Constants.BreakNotAllowedMessage);
            });
    }
}

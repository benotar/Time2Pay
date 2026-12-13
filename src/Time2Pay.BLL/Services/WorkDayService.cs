using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.BLL.Errors;
using Time2Pay.BLL.Mapping.Employments;
using Time2Pay.BLL.Mapping.WorkDays;
using Time2Pay.BLL.Models;
using Time2Pay.BLL.Services.Interfaces;
using Time2Pay.BLL.Utils;
using Time2Pay.DAL;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.WorkDays;
using Time2Pay.Shared.Enums;

namespace Time2Pay.BLL.Services;

public class WorkDayService : IWorkDayService
{
    private readonly IValidator<CreateWorkDayModel> _createValidator;
    private readonly Time2PayDbContext _dbContext;

    public WorkDayService(Time2PayDbContext dbContext, IValidator<CreateWorkDayModel> createValidator)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
    }

    public async Task<Result<WorkDayModel>> GetByIdAsync(string userId, string employmentId, string id,
        CancellationToken cancellationToken)
    {
        var model = await _dbContext.WorkDays
            .AsNoTracking()
            .Where(day => day.Id == id)
            .ByEmploymentId(employmentId)
            .ByUserId(userId)
            .Select(WorkDayHelpers.ProjectToModel())
            .FirstOrDefaultAsync(cancellationToken);

        if (model is null)
        {
            return Result.Failure<WorkDayModel>(WorkDayErrors.NotFound(id));
        }

        return model;
    }

    public async Task<Result<PaginationResult<WorkDayModel>>> GetAsync(string userId, string employmentId,
        WorkDayQueryParameters query, CancellationToken cancellationToken)
    {
        var models = await _dbContext.WorkDays
            .AsNoTracking()
            .ByEmploymentId(employmentId)
            .ByUserId(userId)
            .Where(day => day.Date >= query.From && day.Date <= query.To)
            .OrderBy(day => day.CreatedAtUtc)
            .Select(WorkDayHelpers.ProjectToModel())
            .CreatePaginationResultAsync(query.Page, query.PageSize, cancellationToken);

        return models;
    }

    public async Task<Result<WorkDayModel>> CreateAsync(string userId, string employmentId, CreateWorkDayModel model,
        CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure<WorkDayModel>(ValidationViolation.FromResult(validationResult));
        }

        var employment = await _dbContext.Employments
            .Where(emp => emp.UserId == userId && emp.Id == employmentId)
            .Select(EmploymentHelpers.ProjectToCheckValue(emp => emp.WorkDays.Any(wd => wd.Date == model.Date)))
            .FirstOrDefaultAsync(cancellationToken);

        if (employment is null)
        {
            return Result.Failure<WorkDayModel>(EmploymentErrors.NotFound(employmentId));
        }

        if (employment.EmployeeId != userId)
        {
            return Result.Failure<WorkDayModel>(EmploymentErrors.Forbidden(userId, employmentId));
        }

        if (employment.Value)
        {
            return Result.Failure<WorkDayModel>(WorkDayErrors.Conflict(userId, employmentId, model.Date));
        }

        var entity = model.ToEntity(employmentId);

        _dbContext.WorkDays.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.ToModel();
    }

    public async Task<Result<WorkDayStatisticsModel>> CollectStatistics(string userId, string employmentId,
        WorkDayStatisticsQueryParameters query, CancellationToken cancellationToken)
    {
        // TODO Handle actual salary type
        if (query.SalaryType == SalaryType.Actual)
        {
            return new WorkDayStatisticsModel();
        }

        var ratesByPeriod = await _dbContext.CompensationRates
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .Where(rate => rate.Period.Start <= query.To &&
                           (rate.Period.End == null || rate.Period.End >= query.From))
            .ToDictionaryAsync(rate => rate.Period, rate => new RateModel(rate.Amount, rate.Currency, rate.RateType),
                cancellationToken);

        if (ratesByPeriod.Count == 0)
        {
            return Result.Failure<WorkDayStatisticsModel>(CompensationRateErrors.NotPeriodFound());
        }

        var days = await _dbContext.WorkDays
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .Where(day => day.Date >= query.From && day.Date <= query.To)
            .Where(day => day.DayType == DayType.Work)
            .ToDictionaryAsync(day => day.Date, day => day.DurationMinutes ?? 0, cancellationToken);

        if (days.Count == 0)
        {
            return Result.Failure<WorkDayStatisticsModel>(WorkDayErrors.NotPeriodFound());
        }

        var result = new WorkDayStatisticsModel
        {
            WorkedDays = days.Count,
            SalaryType = SalaryType.Expected
        };

        foreach (var (date, duration) in days)
        {
            var (rateRage, rate) = ratesByPeriod.FirstOrDefault(rate =>
                rate.Key.Start <= date && (rate.Key.End == null || rate.Key.End >= date));

            if (rateRage is null)
            {
                result.DaysWithoutRate.Add(date);
                continue;
            }

            result.WorkedHours += duration / 60;

            switch (rate.RateType)
            {
                case RateType.Hourly:
                    var salary = duration / 60m * rate.Amount;
                    SetSalary(result.Salary, rate.Currency, salary);
                    break;
                case RateType.Monthly:
                    // TODO Handle this branch
                    break;
                case RateType.None:
                default:
                    break;
            }
        }

        return result;
    }


    private static void SetSalary(Dictionary<Currency, decimal> salary, Currency currency, decimal value)
    {
        // TODO Get the actual currency course
        switch (currency)
        {
            case Currency.Uah:
                salary[Currency.Uah] = salary.GetValueOrDefault(Currency.Uah) + value;
                break;
            case Currency.Usd:
                salary[Currency.Usd] = salary.GetValueOrDefault(Currency.Usd) + value * 45;
                break;
            case Currency.Eur:
                salary[Currency.Eur] = salary.GetValueOrDefault(Currency.Eur) + value * 49;
                break;
            case Currency.None:
            default:
                return;
        }
    }
}

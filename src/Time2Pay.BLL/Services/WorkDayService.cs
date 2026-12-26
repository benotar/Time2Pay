using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.BLL.Errors;
using Time2Pay.BLL.Helpers;
using Time2Pay.BLL.Helpers.Employments;
using Time2Pay.BLL.Helpers.WorkDays;
using Time2Pay.BLL.Models;
using Time2Pay.BLL.Services.Interfaces;
using Time2Pay.BLL.Utils;
using Time2Pay.DAL;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.WorkDays;
using Time2Pay.Shared.Enums;

namespace Time2Pay.BLL.Services;

public class WorkDayService : IWorkDayService
{
    private readonly IValidator<CreateWorkDayModel> _createValidator;
    private readonly IDateTimeOffsetProvider _dateTimeOffsetProvider;
    private readonly Time2PayDbContext _dbContext;
    private readonly IValidator<UpdateWorkDayModel> _updateValidator;

    public WorkDayService(Time2PayDbContext dbContext, IValidator<CreateWorkDayModel> createValidator,
        IValidator<UpdateWorkDayModel> updateValidator, IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _dateTimeOffsetProvider = dateTimeOffsetProvider;
    }

    public async Task<Result<WorkDayModel>> GetByIdAsync(string userId, string employmentId, string id,
        CancellationToken cancellationToken)
    {
        var model = await _dbContext.WorkDays
            .AsNoTracking()
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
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
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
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
            .AsNoTracking()
            .ById(employmentId)
            .ByUserId(userId)
            .Select(EmploymentHelpers.ProjectToCheckValue(emp => emp.WorkDays.Any(day => day.Date == model.Date)))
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

    public async Task<Result> UpdateAsync(string userId, string employmentId, string id, UpdateWorkDayModel model,
        CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure(ValidationViolation.FromResult(validationResult));
        }

        // TODO Add validation, checks like create method does
        
        await _dbContext.WorkDays
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .ExecuteUpdateAsync(WorkDayHelpers.ProjectToSetters(model, _dateTimeOffsetProvider), cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(string userId, string employmentId, string id, CancellationToken cancellationToken)
    {
        await _dbContext.WorkDays
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .ExecuteDeleteAsync(cancellationToken);

        return Result.Success();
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
            .AsNoTracking()
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .Where(rate => (rate.Period.End == null || rate.Period.End >= query.From) && rate.Period.Start <= query.To)
            .ToDictionaryAsync(rate => rate.Period, rate => new RateModel(rate.Amount, rate.Currency, rate.RateType),
                cancellationToken);

        if (ratesByPeriod.Count == 0)
        {
            return Result.Failure<WorkDayStatisticsModel>(CompensationRateErrors.NotPeriodFound());
        }

        var days = await _dbContext.WorkDays
            .AsNoTracking()
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .Where(day => day.Date >= query.From && day.Date <= query.To)
            .Where(day => day.DayType == DayType.Work)
            .ToDictionaryAsync(day => day.Date, day => day.DurationMinutes ?? 0, cancellationToken);

        if (days.Count == 0)
        {
            return Result.Failure<WorkDayStatisticsModel>(WorkDayErrors.NotPeriodFound());
        }

        var result = new WorkDayStatisticsModel { WorkedDays = days.Count, SalaryType = SalaryType.Expected };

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
                    rate.Currency.SetSalary(result.Salary, salary);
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
}

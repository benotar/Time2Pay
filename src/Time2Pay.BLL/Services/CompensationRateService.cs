using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.BLL.Errors;
using Time2Pay.BLL.Helpers;
using Time2Pay.BLL.Helpers.CompensationRates;
using Time2Pay.BLL.Helpers.Employments;
using Time2Pay.BLL.Services.Interfaces;
using Time2Pay.BLL.Utils;
using Time2Pay.DAL;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.CompensationRates;

namespace Time2Pay.BLL.Services;

public class CompensationRateService : ICompensationRateService
{
    private readonly IValidator<CreateCompensationRateModel> _createValidator;
    private readonly Time2PayDbContext _dbContext;

    public CompensationRateService(Time2PayDbContext dbContext, IValidator<CreateCompensationRateModel> createValidator)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
    }

    public async Task<Result<CompensationRateModel>> GetByIdAsync(string userId, string employmentId, string id,
        CancellationToken cancellationToken)
    {
        var model = await _dbContext.CompensationRates
            .AsNoTracking()
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .Select(CompensationRateHelpers.ProjectToModel())
            .FirstOrDefaultAsync(cancellationToken);

        if (model is null)
        {
            return Result.Failure<CompensationRateModel>(CompensationRateErrors.NotFound(id));
        }

        return model;
    }

    public async Task<Result<PaginationResult<CompensationRateModel>>> GetAsync(string userId, string employmentId,
        CommonQueryParameters query, CancellationToken cancellationToken)
    {
        var models = await _dbContext.CompensationRates
            .AsNoTracking()
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .OrderBy(rate => rate.CreatedAtUtc)
            .Select(CompensationRateHelpers.ProjectToModel())
            .CreatePaginationResultAsync(query.Page, query.PageSize, cancellationToken);

        return models;
    }

    public async Task<Result<CompensationRateModel>> CreateAsync(string userId, string employmentId,
        CreateCompensationRateModel model, CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure<CompensationRateModel>(ValidationViolation.FromResult(validationResult));
        }

        var newEnd = model.Period.End ?? DateOnly.MaxValue;

        var employmentCheck = await _dbContext.Employments
            .AsNoTracking()
            .ById(employmentId)
            .Select(EmploymentHelpers.ProjectToCheckValue(emp => emp.CompensationRates.Any(rate =>
                rate.Period.Start <= newEnd && model.Period.Start <= (rate.Period.End ?? DateOnly.MaxValue))))
            .FirstOrDefaultAsync(cancellationToken);

        if (employmentCheck is null)
        {
            return Result.Failure<CompensationRateModel>(EmploymentErrors.NotFound(employmentId));
        }

        if (employmentCheck.EmployeeId != userId)
        {
            return Result.Failure<CompensationRateModel>(EmploymentErrors.Forbidden(userId, employmentId));
        }

        if (employmentCheck.Value)
        {
            return Result.Failure<CompensationRateModel>(CompensationRateErrors.Conflict());
        }

        var entity = model.ToEntity(employmentId);

        _dbContext.CompensationRates.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.ToModel();
    }
}

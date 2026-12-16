using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.BLL.Errors;
using Time2Pay.BLL.Helpers;
using Time2Pay.BLL.Helpers.Employments;
using Time2Pay.BLL.Services.Interfaces;
using Time2Pay.BLL.Utils;
using Time2Pay.DAL;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.Employments;

namespace Time2Pay.BLL.Services;

public sealed class EmploymentService : IEmploymentService
{
    private readonly IValidator<CreateEmploymentModel> _createValidator;
    private readonly IDateTimeOffsetProvider _dateTimeOffsetProvider;
    private readonly Time2PayDbContext _dbContext;
    private readonly IValidator<UpdateEmploymentModel> _updateValidator;

    public EmploymentService(IValidator<CreateEmploymentModel> createValidator, Time2PayDbContext dbContext,
        IValidator<UpdateEmploymentModel> updateValidator, IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _dateTimeOffsetProvider = dateTimeOffsetProvider;
    }

    public async Task<Result<EmploymentModel>> GetByIdAsync(string userId, string id, CancellationToken cancellationToken)
    {
        var model = await _dbContext.Employments
            .AsNoTracking()
            .ById(id)
            .ByUserId(userId)
            .Select(EmploymentHelpers.ProjectToModel())
            .FirstOrDefaultAsync(cancellationToken);

        if (model is null)
        {
            return Result.Failure<EmploymentModel>(EmploymentErrors.NotFound(id));
        }

        return model;
    }

    public async Task<Result<PaginationResult<EmploymentModel>>> GetAsync(string userId, CommonQueryParameters query,
        CancellationToken cancellationToken)
    {
        var models = await _dbContext.Employments
            .AsNoTracking()
            .ByUserId(userId)
            .WhereAnyContains(query.Search, emp => emp.Name, emp => emp.Description)
            .OrderBy(employment => employment.CreatedAtUtc)
            .Select(EmploymentHelpers.ProjectToModel())
            .CreatePaginationResultAsync(query.Page, query.PageSize, cancellationToken);

        return models;
    }

    public async Task<Result<EmploymentModel>> CreateAsync(string userId, CreateEmploymentModel model,
        CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure<EmploymentModel>(ValidationViolation.FromResult(validationResult));
        }

        var entity = model.ToEntity(userId);

        _dbContext.Employments.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.ToModel();
    }

    public async Task<Result> UpdateAsync(string userId, string id, UpdateEmploymentModel model,
        CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure(ValidationViolation.FromResult(validationResult));
        }

        await _dbContext.Employments
            .ById(id)
            .ByUserId(userId)
            .ByNotDeleted()
            .ExecuteUpdateAsync(EmploymentHelpers.ProjectToUpdate(model, _dateTimeOffsetProvider), cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(string userId, string id, CancellationToken cancellationToken)
    {
        await _dbContext.Employments.ById(id)
            .ByUserId(userId)
            .ByNotDeleted()
            .ExecuteUpdateAsync(EmploymentHelpers.ProjectToDelete(_dateTimeOffsetProvider), cancellationToken);

        return Result.Success();
    }
}

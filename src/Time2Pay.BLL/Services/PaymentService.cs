using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Time2Pay.BLL.Errors;
using Time2Pay.BLL.Helpers;
using Time2Pay.BLL.Helpers.Employments;
using Time2Pay.BLL.Helpers.Payments;
using Time2Pay.BLL.Services.Interfaces;
using Time2Pay.BLL.Utils;
using Time2Pay.DAL;
using Time2Pay.DAL.Providers.Interfaces;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.Payments;

namespace Time2Pay.BLL.Services;

public class PaymentService : IPaymentService
{
    private readonly IValidator<CreatePaymentModel> _createValidator;
    private readonly IDateTimeOffsetProvider _dateTimeOffsetProvider;
    private readonly Time2PayDbContext _dbContext;
    private readonly IValidator<UpdatePaymentModel> _updateValidator;

    public PaymentService(Time2PayDbContext dbContext, IValidator<CreatePaymentModel> createValidator,
        IValidator<UpdatePaymentModel> updateValidator, IDateTimeOffsetProvider dateTimeOffsetProvider)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _dateTimeOffsetProvider = dateTimeOffsetProvider;
    }

    public async Task<Result<PaymentModel>> GetByIdAsync(string userId, string employmentId, string id,
        CancellationToken cancellationToken)
    {
        var model = await _dbContext.Payments
            .AsNoTracking()
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .Select(PaymentHelpers.ProjectToModel())
            .FirstOrDefaultAsync(cancellationToken);

        if (model is null)
        {
            return Result.Failure<PaymentModel>(PaymentHelpers.NotFoundError(id));
        }

        return model;
    }

    public async Task<Result<PaginationResult<PaymentModel>>> GetAsync(string userId, string employmentId,
        CommonQueryParameters query,
        CancellationToken cancellationToken)
    {
        var models = await _dbContext.Payments
            .AsNoTracking()
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .OrderBy(rate => rate.CreatedAtUtc)
            .Select(PaymentHelpers.ProjectToModel())
            .CreatePaginationResultAsync(query.Page, query.PageSize, cancellationToken);

        return models;
    }

    public async Task<Result<PaymentModel>> CreateAsync(string userId, string employmentId, CreatePaymentModel model,
        CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure<PaymentModel>(ValidationViolation.FromResult(validationResult));
        }

        var employmentCheck = await _dbContext.Employments
            .AsNoTracking()
            .ById(employmentId)
            .Select(EmploymentHelpers.ProjectToCheckValue(_ => true))
            .FirstOrDefaultAsync(cancellationToken);

        if (employmentCheck is null)
        {
            return Result.Failure<PaymentModel>(EmploymentErrors.NotFound(employmentId));
        }

        if (employmentCheck.EmployeeId != userId)
        {
            return Result.Failure<PaymentModel>(EmploymentErrors.Forbidden(userId, employmentId));
        }

        var entity = model.ToEntity(employmentId);

        _dbContext.Payments.Add(entity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.ToModel();
    }

    public async Task<Result> UpdateAsync(string userId, string employmentId, string id, UpdatePaymentModel model,
        CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(model, cancellationToken);

        if (!validationResult.IsValid)
        {
            return Result.Failure<PaymentModel>(ValidationViolation.FromResult(validationResult));
        }

        var employmentCheck = await _dbContext.Employments
            .AsNoTracking()
            .ById(employmentId)
            .Select(EmploymentHelpers.ProjectToCheckValue(_ => true))
            .FirstOrDefaultAsync(cancellationToken);

        if (employmentCheck is null)
        {
            return Result.Failure<PaymentModel>(EmploymentErrors.NotFound(employmentId));
        }

        if (employmentCheck.EmployeeId != userId)
        {
            return Result.Failure<PaymentModel>(EmploymentErrors.Forbidden(userId, employmentId));
        }

        await _dbContext.Payments
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .ExecuteUpdateAsync(PaymentHelpers.ProjectToSetters(model, _dateTimeOffsetProvider), cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(string userId, string employmentId, string id, CancellationToken cancellationToken)
    {
        await _dbContext.Payments
            .ById(id)
            .ByUserId(userId)
            .ByEmploymentId(employmentId)
            .ExecuteDeleteAsync(cancellationToken);

        return Result.Success();
    }
}

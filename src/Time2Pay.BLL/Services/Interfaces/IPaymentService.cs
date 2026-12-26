using Time2Pay.BLL.Utils;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.Payments;

namespace Time2Pay.BLL.Services.Interfaces;

public interface IPaymentService
{
    Task<Result<PaymentModel>> GetByIdAsync(string userId, string employmentId, string id, CancellationToken cancellationToken);

    Task<Result<PaginationResult<PaymentModel>>> GetAsync(string userId, string employmentId,
        CommonQueryParameters query, CancellationToken cancellationToken);

    Task<Result<PaymentModel>> CreateAsync(string userId, string employmentId, CreatePaymentModel model,
        CancellationToken cancellationToken);

    Task<Result> UpdateAsync(string userId, string employmentId, string id, UpdatePaymentModel model,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(string userId, string employmentId, string id, CancellationToken cancellationToken);
}

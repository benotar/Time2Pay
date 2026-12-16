using Time2Pay.BLL.Utils;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.WorkDays;

namespace Time2Pay.BLL.Services.Interfaces;

public interface IWorkDayService
{
    Task<Result<WorkDayModel>> GetByIdAsync(string userId, string employmentId, string id,
        CancellationToken cancellationToken);

    Task<Result<PaginationResult<WorkDayModel>>> GetAsync(string userId, string employmentId,
        WorkDayQueryParameters query, CancellationToken cancellationToken);

    Task<Result<WorkDayModel>> CreateAsync(string userId, string employmentId, CreateWorkDayModel model,
        CancellationToken cancellationToken);

    Task<Result<WorkDayStatisticsModel>> CollectStatistics(string userId, string employmentId,
        WorkDayStatisticsQueryParameters query, CancellationToken cancellationToken);

    Task<Result> UpdateAsync(string userId, string employmentId, string id, UpdateWorkDayModel model,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(string userId, string employmentId, string id, CancellationToken cancellationToken);
}

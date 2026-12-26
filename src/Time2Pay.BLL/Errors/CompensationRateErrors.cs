using Time2Pay.BLL.Utils;
using Time2Pay.DAL.Entities;

namespace Time2Pay.BLL.Errors;

// TODO Move to CompensationRateHelpers
public static class CompensationRateErrors
{
    public static Error NotFound(string id)
    {
        return CommonErrors.NotFound(id, nameof(CompensationRate));
    }

    public static Error NotPeriodFound()
    {
        return Error.NotFound($"{nameof(CompensationRate)}.NotFound",
            "The rates by the given period was not found in the database");
    }

    public static Error Conflict()
    {
        return Error.Conflict($"{nameof(CompensationRate)}.Conflict",
            "There is already an active compensation rate or overlap");
    }
}

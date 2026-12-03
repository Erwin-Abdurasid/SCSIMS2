namespace SCSIMS2.API.Extensions;

public static class FeeExtensions
{
    public static FeeDTO? ToFeeDTO(this Models.Fee? model)
    {
        if (model == null) return null;

        return new FeeDTO
        {
            Status = ""
        };
    }

    public static List<FeeListDTO>? ToFeeListDTO(this List<Models.Fee>? models)
    {
        if (models == null) return null;

        if (models.Count == 0) return [];

        return (from model in models
                select new FeeListDTO
                {
                    FeeId = model.FeeId,
                    Reason = model.Reason,
                    AmountDue = model.AmountDue,
                    DueDate = model.DueDate,
                    FirstName = model.Student?.FirstName ?? "",
                    LastName = model.Student?.LastName ?? ""
                }).ToList();
    }
}

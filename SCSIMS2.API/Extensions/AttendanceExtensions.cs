namespace SCSIMS2.API.Extensions;

public static class AttendanceExtensions
{
    public static AttendanceDTO? ToAttendanceDTO(this Models.Attendance? model)
    {
        if (model == null) return null;

        return new AttendanceDTO
        {
            Status = ""
        };
    }

    public static List<AttendanceListDTO>? ToAttendanceListDTO(this List<Models.Attendance>? models)
    {
        if (models == null) return null;

        if (models.Count == 0) return [];

        return (from model in models
                select new AttendanceListDTO
                {
                    AttendanceId = model.AttendanceId,
                    Date = model.Date,
                    Status = model.Status
                }).ToList();
    }
}

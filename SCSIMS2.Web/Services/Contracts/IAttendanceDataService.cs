namespace SCSIMS2.Web.Services.Contracts;

public interface IAttendanceDataService
{
    Task<List<AttendanceListDTO>?> GetAllDataAsync(CancellationToken cancellationToken);
    //Task<StudentViewModel?> GetDatum(int id);
}

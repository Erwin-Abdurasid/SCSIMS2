namespace SCSIMS2.Web.Services;

public class AttendanceDataService : IAttendanceDataService
{
    private readonly HttpClient _httpClient;

    public AttendanceDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<AttendanceListDTO>?> GetAllDataAsync(CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<AttendanceListDTO>>("/api/Attendance", cancellationToken);
    }
}

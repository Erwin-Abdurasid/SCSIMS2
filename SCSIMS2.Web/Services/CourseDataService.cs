namespace SCSIMS2.Web.Services;

public class CourseDataService : ICourseDataService
{
    private readonly HttpClient _httpClient;

    public CourseDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CourseListDTO>?> GetAllDataAsync(CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<CourseListDTO>>("/api/Course", cancellationToken);
    }
}

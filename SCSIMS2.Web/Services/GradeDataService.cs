namespace SCSIMS2.Web.Services;

public class GradeDataService : IGradeDataService
{
    private readonly HttpClient _httpClient;

    public GradeDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<GradeListDTO>?> GetAllDataAsync(CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<GradeListDTO>>("/api/Grade", cancellationToken);
    }
}

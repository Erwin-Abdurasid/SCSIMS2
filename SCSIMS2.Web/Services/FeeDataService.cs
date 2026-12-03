namespace SCSIMS2.Web.Services;

public class FeeDataService : IFeeDataService
{
    private readonly HttpClient _httpClient;

    public FeeDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<FeeListDTO>?> GetAllDataAsync(CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<FeeListDTO>>("/api/Fee", cancellationToken);
    }
}

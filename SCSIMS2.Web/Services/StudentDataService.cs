namespace SCSIMS2.Web.Services;

public class StudentDataService : IStudentDataService
{
    private readonly HttpClient _httpClient;

    public StudentDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<StudentListDTO>?> GetAllDataAsync(CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<StudentListDTO>>("/api/Student", cancellationToken);
    }

    public async Task<StudentDTO?> GetDatumAsync(int id, CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<StudentDTO>($"/api/Student/{id}", cancellationToken);
    }

    public async Task AddDatumAsync(UpdateAndAddStudentDTO vm, CancellationToken cancellationToken)
    {
        HttpResponseMessage result = await _httpClient.PostAsJsonAsync("/api/Student", vm, cancellationToken);
        
        if (!result.IsSuccessStatusCode)
        {
            throw new Exception($"{result.StatusCode.ToString()}: {result.ReasonPhrase}");
        }
    }

    public async Task UpdateDatumAsync(int id, UpdateAndAddStudentDTO vm, CancellationToken cancellationToken)
    {
        HttpResponseMessage result = await _httpClient.PutAsJsonAsync($"/api/Student/{id}", vm, cancellationToken);

        if (!result.IsSuccessStatusCode)
        {
            throw new Exception($"{result.StatusCode.ToString()}: {result.ReasonPhrase}");
        }
    }

    public async Task DeleteDatumAsync(int id, CancellationToken cancellationToken)
    {
        HttpResponseMessage result = await _httpClient.DeleteAsync($"/api/Student/{id}", cancellationToken);

        if (!result.IsSuccessStatusCode)
        {
            throw new Exception($"{result.StatusCode.ToString()}: {result.ReasonPhrase}");
        }
    }
}

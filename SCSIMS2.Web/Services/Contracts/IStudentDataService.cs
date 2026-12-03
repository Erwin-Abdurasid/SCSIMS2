namespace SCSIMS2.Web.Services.Contracts;

public interface IStudentDataService
{
    Task<List<StudentListDTO>?> GetAllDataAsync(CancellationToken cancellationToken);
    Task<StudentDTO?> GetDatumAsync(int id, CancellationToken cancellationToken);
    Task AddDatumAsync(UpdateAndAddStudentDTO vm, CancellationToken cancellationToken);
    Task UpdateDatumAsync(int id, UpdateAndAddStudentDTO vm, CancellationToken cancellationToken);
    Task DeleteDatumAsync(int id, CancellationToken cancellationToken);
}

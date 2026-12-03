namespace SCSIMS2.Web.Services.Contracts;

public interface IGradeDataService
{
    Task<List<GradeListDTO>?> GetAllDataAsync(CancellationToken cancellationToken);
    //Task<StudentViewModel?> GetDatum(int id);
}

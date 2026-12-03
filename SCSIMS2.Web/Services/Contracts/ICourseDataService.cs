namespace SCSIMS2.Web.Services.Contracts;

public interface ICourseDataService
{
    Task<List<CourseListDTO>?> GetAllDataAsync(CancellationToken cancellationToken);
    //Task<StudentViewModel?> GetDatum(int id);
}

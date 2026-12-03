namespace SCSIMS2.Web.Services.Contracts;

public interface IFeeDataService
{
    Task<List<FeeListDTO>?> GetAllDataAsync(CancellationToken cancellationToken);
    //Task<StudentViewModel?> GetDatum(int id);
}

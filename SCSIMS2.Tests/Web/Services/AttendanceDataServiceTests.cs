//using Moq;
//using SCSIMS2.DTO;
//using SCSIMS2.Web.Services;
//using System.Net.Http.Json;

//namespace SCSIMS2.Tests.Web.Services;

//public class AttendanceDataServiceTests
//{
//    private readonly AttendanceDataService _attDataSrvc;
//    private readonly Mock<HttpClient> _mockHttpClient;

//    public AttendanceDataServiceTests()
//    {
//        _mockHttpClient = new Mock<HttpClient>();
//        _attDataSrvc = new AttendanceDataService(_mockHttpClient.Object);
//    }

//    [Fact]
//    public async Task GetAllDataAsyncTest()
//    {
//        // Arrange
//        _mockHttpClient.Setup(x => x.GetFromJsonAsync<List<AttendanceListDTO>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(new List<AttendanceListDTO>
//            {
//                new AttendanceListDTO
//                {
//                    AttendanceId = 1,
//                    Status = "Absent",
//                    Date = DateTime.Now
//                }
//            });

//        // Act
//        var result = await _attDataSrvc.GetAllDataAsync(It.IsAny<CancellationToken>());

//        // Assert
//        Assert.NotNull(result);
//    }
//}
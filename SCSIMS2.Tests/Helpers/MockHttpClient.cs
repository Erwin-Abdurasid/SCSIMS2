//using Moq;

//namespace SCSIMS2.Tests.Helpers;

//public class MockHttpClient
//{
//    // Helper method to create a mocked HttpClient for testing
//    private HttpClient CreateMockHttpClient(HttpResponseMessage response)
//    {
//        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
//        mockHttpMessageHandler
//            .SetupSendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>())
//            .ReturnsAsync(response);

//        return new HttpClient(mockHttpMessageHandler.Object)
//        {
//            BaseAddress = new System.Uri("http://localhost/") // A base address is often good practice for HttpClient
//        };
//    }
//}

//public static class MoqHttpMessageHandlerExtensions
//{
//    public static ISetup<HttpMessageHandler, Task<HttpResponseMessage>> SetupSendAsync(
//        this Mock<HttpMessageHandler> mock,
//        HttpRequestMessage request,
//        CancellationToken cancellationToken)
//    {
//        return mock.Setup(m => m.SendAsync(request, cancellationToken));
//    }
//}
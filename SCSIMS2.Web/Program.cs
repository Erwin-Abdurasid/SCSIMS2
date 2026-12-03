namespace SCSIMS2.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddScoped(sp => new HttpClient
        {
            BaseAddress = new Uri(builder.Configuration["BackendUrl"] ?? "https://localhost:7034")
        });

        // Custom Services
        builder.Services.AddScoped<IMainBodyManagerService, MainBodyManagerService>();
        builder.Services.AddScoped<IStudentDataService, StudentDataService>();
        builder.Services.AddScoped<ICourseDataService, CourseDataService>();
        builder.Services.AddScoped<IGradeDataService, GradeDataService>();
        builder.Services.AddScoped<IAttendanceDataService, AttendanceDataService>();
        builder.Services.AddScoped<IFeeDataService, FeeDataService>();
        builder.Services.AddScoped<IHTMLParserService, HTMLParserService>();
        builder.Services.AddScoped<IMessageModalService, MessageModalService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IFocusSetterService, FocusSetterService>();

        await builder.Build().RunAsync();
    }
}

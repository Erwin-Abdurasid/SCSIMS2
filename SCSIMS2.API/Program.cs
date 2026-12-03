namespace SCSIMS2.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddDbContext<Data.AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MainDB")));

        builder.Services.AddAuthorization();

        builder.Services.AddIdentityApiEndpoints<Models.User>()
            .AddEntityFrameworkStores<Data.AppDbContext>();

        builder.Services.AddCors();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        app.UseHttpsRedirection();

        if (app.Environment.IsDevelopment())
        {
            app.UseCors(policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .WithHeaders(HeaderNames.ContentType);
            });
        }
        else
        {
            app.UseCors(policy =>
            {
                policy.WithOrigins("https://localhost:7256", "http://localhost:5044")
                    .AllowAnyMethod()
                    .WithHeaders(HeaderNames.ContentType);
            });
        }

        app.MapIdentityApi<Models.User>();

        app.UseAuthentication();
        app.UseAuthorization();

        // Endpoints
        app.MapDepartmentEndpoints();
        app.MapDegreeEndpoints();
        app.MapStudentEndpoints();
        app.MapCourseEndpoints();
        app.MapGradeEndpoints();
        app.MapEnrollmentEndpoints();
        app.MapAttendanceEndpoints();
        app.MapFeeEndpoints();

        app.Run();
    }
}

namespace SCSIMS2.API.Endpoints;

public static class AttendanceEndpoints
{
	public static void MapAttendanceEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Attendance");

        // Endpoint for getting all of the attendance data
        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var attendance = await db.Attendances.ToListAsync(cancellationToken);
            return attendance.ToAttendanceListDTO();
        })
        .Produces<List<AttendanceListDTO>>(StatusCodes.Status200OK);

        // Endpoint for getting a specific attendance data based on ID
        group.MapGet("/{id}", async  (int attendanceid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Attendances.AsNoTracking()
                .FirstOrDefaultAsync(model => model.AttendanceId == attendanceid, cancellationToken)
                is Models.Attendance model
                    ? Results.Ok(model)
                    : Results.NotFound();
        })
        .Produces<Models.Attendance>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // Endpoint for updating a specific attendance data based on ID
        group.MapPut("/{id}", async  (int attendanceid, Models.Attendance attendance, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Attendances
                .Where(model => model.AttendanceId == attendanceid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.AttendanceId, attendance.AttendanceId)
                  .SetProperty(m => m.StudentId, attendance.StudentId)
                  .SetProperty(m => m.CourseId, attendance.CourseId)
                  .SetProperty(m => m.Date, attendance.Date)
                  .SetProperty(m => m.Status, attendance.Status),
                  cancellationToken
                  );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        // Endpoint for adding a new attendance data
        group.MapPost("/", async (Models.Attendance attendance, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Attendances.Add(attendance);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Attendance/{attendance.AttendanceId}",attendance);
        })
        .Produces<Models.Attendance>(StatusCodes.Status201Created);

        // Endpoint for deleting a specific attendance data based on ID
        group.MapDelete("/{id}", async  (int attendanceid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Attendances
                .Where(model => model.AttendanceId == attendanceid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }

}
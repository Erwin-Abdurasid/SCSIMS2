namespace SCSIMS2.API.Endpoints;

public static class EnrollmentEndpoints
{
	public static void MapEnrollmentEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Enrollment");

        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Enrollments.ToListAsync(cancellationToken);
        })
        .Produces<List<Models.Enrollment>>(StatusCodes.Status200OK);

        group.MapGet("/{id}", async  (int enrollmentid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Enrollments.AsNoTracking()
                .FirstOrDefaultAsync(model => model.EnrollmentId == enrollmentid, cancellationToken)
                is Models.Enrollment model
                    ? Results.Ok(model)
                    : Results.NotFound();
        })
        .Produces<Models.Enrollment>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{id}", async  (int enrollmentid, Models.Enrollment enrollment, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Enrollments
                .Where(model => model.EnrollmentId == enrollmentid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.EnrollmentId, enrollment.EnrollmentId)
                  .SetProperty(m => m.StudentId, enrollment.StudentId)
                  .SetProperty(m => m.CourseId, enrollment.CourseId)
                  .SetProperty(m => m.Semester, enrollment.Semester)
                  .SetProperty(m => m.Status, enrollment.Status),
                  cancellationToken
                  );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        group.MapPost("/", async (Models.Enrollment enrollment, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Enrollments.Add(enrollment);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Enrollment/{enrollment.EnrollmentId}",enrollment);
        })
        .Produces<Models.Enrollment>(StatusCodes.Status201Created);

        group.MapDelete("/{id}", async  (int enrollmentid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Enrollments
                .Where(model => model.EnrollmentId == enrollmentid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }

}
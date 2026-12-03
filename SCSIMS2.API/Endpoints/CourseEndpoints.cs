namespace SCSIMS2.API.Endpoints;

public static class CourseEndpoints
{
	public static void MapCourseEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Course");

        // Endpoint for getting all of the course data
        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var courses = await db.Courses.ToListAsync(cancellationToken);
            return courses.ToCourseListDTO();
        })
        .Produces<List<CourseListDTO>>(StatusCodes.Status200OK);

        // Endpoint for getting a specific course data based on ID
        group.MapGet("/{id}", async  (int courseid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Courses.AsNoTracking()
                .FirstOrDefaultAsync(model => model.CourseId == courseid, cancellationToken)
                is Models.Course model
                    ? Results.Ok(model)
                    : Results.NotFound();
        })
        .Produces<Models.Course>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // Endpoint for updating a specific course data based on ID
        group.MapPut("/{id}", async  (int courseid, Models.Course course, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Courses
                .Where(model => model.CourseId == courseid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.CourseId, course.CourseId)
                  .SetProperty(m => m.DegreeId, course.DegreeId)
                  .SetProperty(m => m.DepartmentId, course.DepartmentId)
                  .SetProperty(m => m.CourseName, course.CourseName)
                  .SetProperty(m => m.CourseCode, course.CourseCode)
                  .SetProperty(m => m.Credits, course.Credits),
                  cancellationToken
                  );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        // Endpoint for adding a new course data
        group.MapPost("/", async (Models.Course course, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Courses.Add(course);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Course/{course.CourseId}",course);
        })
        .Produces<Models.Course>(StatusCodes.Status201Created);

        // Endpoint for deleting a specific course data based on ID
        group.MapDelete("/{id}", async  (int courseid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Courses
                .Where(model => model.CourseId == courseid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }
}
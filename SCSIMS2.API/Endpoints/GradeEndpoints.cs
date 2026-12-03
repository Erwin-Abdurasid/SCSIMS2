namespace SCSIMS2.API.Endpoints;

public static class GradeEndpoints
{
	public static void MapGradeEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Grade");

        // Endpoint for getting all of the grade data
        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var grades = await db.Grades.ToListAsync(cancellationToken);
            return grades.ToGradeListDTO();
        })
        .Produces<List<GradeListDTO>>(StatusCodes.Status200OK);

        // Endpoint for getting a specific grade data based on ID
        group.MapGet("/{id}", async  (int gradeid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Grades.AsNoTracking()
                .FirstOrDefaultAsync(model => model.GradeId == gradeid, cancellationToken)
                is Models.Grade model
                    ? Results.Ok(model)
                    : Results.NotFound();
        })
        .Produces<Models.Grade>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // Endpoint for updating a specific grade data based on ID
        group.MapPut("/{id}", async  (int gradeid, Models.Grade grade, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Grades
                .Where(model => model.GradeId == gradeid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.GradeId, grade.GradeId)
                  .SetProperty(m => m.StudentId, grade.StudentId)
                  .SetProperty(m => m.CourseId, grade.CourseId)
                  .SetProperty(m => m.Semester, grade.Semester)
                  .SetProperty(m => m.ActualGrade, grade.ActualGrade)
                  .SetProperty(m => m.GPA, grade.GPA),
                  cancellationToken
                  );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        // Endpoint for adding a new grade data
        group.MapPost("/", async (Models.Grade grade, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Grades.Add(grade);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Grade/{grade.GradeId}",grade);
        })
        .Produces<Models.Grade>(StatusCodes.Status201Created);

        // Endpoint for deleting a specific grade data based on ID
        group.MapDelete("/{id}", async  (int gradeid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Grades
                .Where(model => model.GradeId == gradeid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }

}
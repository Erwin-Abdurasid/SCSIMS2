namespace SCSIMS2.API.Endpoints;

public static class DegreeEndpoints
{
	public static void MapDegreeEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Degree");

        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Degrees.ToListAsync(cancellationToken);
        })
        .Produces<List<Models.Degree>>(StatusCodes.Status200OK)
        .AllowAnonymous();

        group.MapGet("/{id}", async  (int id, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var degree = await db.Degrees.AsNoTracking()
                .FirstOrDefaultAsync(model => model.DegreeId == id, cancellationToken);

            return degree is Models.Degree model ? 
                Results.Ok(model) : Results.NotFound();
        })
        .Produces<Models.Degree>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .AllowAnonymous();

        group.MapPut("/{id}", async  (int degreeid, Models.Degree degree, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Degrees
                .Where(model => model.DegreeId == degreeid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.DegreeId, degree.DegreeId)
                  .SetProperty(m => m.DepartmentId, degree.DepartmentId)
                  .SetProperty(m => m.DegreeName, degree.DegreeName)
                  .SetProperty(m => m.DegreeAbbr, degree.DegreeAbbr)
                  .SetProperty(m => m.Description, degree.Description)
                  .SetProperty(m => m.DegreeType, degree.DegreeType)
                  .SetProperty(m => m.RequiredCredits, degree.RequiredCredits)
                  .SetProperty(m => m.Duration, degree.Duration),
                  cancellationToken
                  );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        group.MapPost("/", async (Models.Degree degree, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Degrees.Add(degree);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Degree/{degree.DegreeId}",degree);
        })
        .Produces<Models.Degree>(StatusCodes.Status201Created);

        group.MapDelete("/{id}", async  (int degreeid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Degrees
                .Where(model => model.DegreeId == degreeid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }

}
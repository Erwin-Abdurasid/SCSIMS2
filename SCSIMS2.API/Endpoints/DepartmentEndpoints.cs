namespace SCSIMS2.API.Endpoints;

public static class DepartmentEndpoints
{
    public static void MapDepartmentEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Department");

        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Departments.ToListAsync(cancellationToken);
        })
        .Produces<List<Models.Department>>(StatusCodes.Status200OK)
        .AllowAnonymous();

        group.MapGet("/{id}", async (int id, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var dept = await db.Departments.AsNoTracking()
                .FirstOrDefaultAsync(model => model.DepartmentId == id, cancellationToken);

            return dept is Models.Department model ?
                Results.Ok(model) : Results.NotFound();
        })
        .Produces<Models.Department>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .AllowAnonymous();

        group.MapPut("/{id}", async (int departmentid, Models.Department department, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Departments
                .Where(model => model.DepartmentId == departmentid)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.DepartmentId, department.DepartmentId)
                    .SetProperty(m => m.DepartmentName, department.DepartmentName)
                    .SetProperty(m => m.DepartmentHead, department.DepartmentHead),
                    cancellationToken
                    );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent)
        .AllowAnonymous();

        group.MapPost("/", async (Models.Department department, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Departments.Add(department);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Department/{department.DepartmentId}", department);
        })
        .Produces<Models.Department>(StatusCodes.Status201Created)
        .AllowAnonymous();

        group.MapDelete("/{id}", async (int departmentid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Departments
                .Where(model => model.DepartmentId == departmentid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent)
        .AllowAnonymous();
    }
}

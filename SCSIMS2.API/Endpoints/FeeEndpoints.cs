namespace SCSIMS2.API.Endpoints;

public static class FeeEndpoints
{
	public static void MapFeeEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Fee");

        // Endpoint for getting all of the fee data
        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var fees = await db.Fees.Include(x => x.Student).ToListAsync(cancellationToken);
            return fees.ToFeeListDTO();
        })
        .Produces<List<FeeListDTO>>(StatusCodes.Status200OK);

        // Endpoint for getting a specific fee data based on ID
        group.MapGet("/{id}", async  (int feeid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            return await db.Fees.AsNoTracking()
                .FirstOrDefaultAsync(model => model.FeeId == feeid, cancellationToken)
                is Models.Fee model
                    ? Results.Ok(model)
                    : Results.NotFound();
        })
        .Produces<Models.Fee>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // Endpoint for updating a specific fee data based on ID
        group.MapPut("/{id}", async  (int feeid, Models.Fee fee, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Fees
                .Where(model => model.FeeId == feeid)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.FeeId, fee.FeeId)
                  .SetProperty(m => m.StudentId, fee.StudentId)
                  .SetProperty(m => m.AmountDue, fee.AmountDue)
                  .SetProperty(m => m.AmountPaid, fee.AmountPaid)
                  .SetProperty(m => m.DueDate, fee.DueDate)
                  .SetProperty(m => m.Status, fee.Status),
                  cancellationToken
                  );
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        // Endpoint for adding a new fee data
        group.MapPost("/", async (Models.Fee fee, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            db.Fees.Add(fee);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/Fee/{fee.FeeId}",fee);
        })
        .Produces<Models.Fee>(StatusCodes.Status201Created);

        // Endpoint for deleting a specific fee data based on ID
        group.MapDelete("/{id}", async  (int feeid, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var affected = await db.Fees
                .Where(model => model.FeeId == feeid)
                .ExecuteDeleteAsync(cancellationToken);
            return affected == 1 ? Results.Ok() : Results.NotFound();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }

}
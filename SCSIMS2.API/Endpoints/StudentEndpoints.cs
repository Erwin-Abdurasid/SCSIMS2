namespace SCSIMS2.API.Endpoints;

public static class StudentEndpoints
{
	public static void MapStudentEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Student");

        // Endpoint for getting all of the student data
        group.MapGet("/", async (Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var students = await db.Students.ToListAsync(cancellationToken);
            return students.ToStudentListDTO();
        })
        .Produces<List<StudentListDTO>>(StatusCodes.Status200OK);

        // Endpoint for getting a specific student data based on ID
        group.MapGet("/{id:int}", async (int id, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            var student = await db.Students
                .Include(model => model.Degree)
                .ThenInclude(model => model!.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(model => model.StudentId == id, cancellationToken);

            return student is Models.Student model ?
                Results.Ok(model.ToStudentDTO()) : Results.NotFound();
        })
        .Produces<StudentDTO>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // Endpoint for updating a specific student data based on ID
        group.MapPut("/{id:int}", async (int id, [FromBody] UpdateAndAddStudentDTO dto, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            Models.Student? student = await db.Students
                .FirstOrDefaultAsync(model => model.StudentId == id, cancellationToken);

            if (student != null)
            {
                student.FirstName = dto.FirstName;
                student.LastName = dto.LastName;
                student.Gender = dto.Gender;
                student.DOB = dto.DOB;
                student.PhoneNumber = dto.PhoneNumber;
                student.Email = dto.Email;
                student.Address = dto.Address;
                student.GuardianName = dto.GuardianName;
                student.AdmissionDate = dto.AdmissionDate;
                student.CurrentYear = dto.CurrentYear;

                db.Students.Update(student);
                await db.SaveChangesAsync(cancellationToken);
            }
            else
            {
                return Results.NotFound();
            }

            return Results.Ok();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        // Endpoint for adding a new student data
        group.MapPost("/", async ([FromBody] UpdateAndAddStudentDTO studentDto, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            Models.Student student = studentDto.ToStudentModel();
            db.Students.Add(student);
            await db.SaveChangesAsync(cancellationToken);
            return Results.Created();
        })
        .Produces(StatusCodes.Status201Created);

        // Endpoint for deleting a specific student data based on ID
        group.MapDelete("/{id:int}", async  (int id, Data.AppDbContext db, CancellationToken cancellationToken) =>
        {
            Models.Student? student = await db.Students
                .FirstOrDefaultAsync(model => model.StudentId == id, cancellationToken);

            if (student != null)
            {
                db.Students.Remove(student);
                await db.SaveChangesAsync(cancellationToken);
            }
            else
            {
                return Results.NotFound();
            }

            return Results.Ok();
        })
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);
    }
}
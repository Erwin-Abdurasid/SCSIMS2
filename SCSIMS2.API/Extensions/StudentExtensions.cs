namespace SCSIMS2.API.Extensions;

public static class StudentExtensions
{
    public static StudentDTO? ToStudentDTO(this Models.Student? model)
    {
        if (model == null) return null;

        return new StudentDTO
        {
            StudentId = model.StudentId,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Gender = model.Gender,
            DOB = model.DOB,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email,
            Address = model.Address,
            GuardianName = model.GuardianName,
            AdmissionDate = model.AdmissionDate,
            CurrentYear = model.CurrentYear,
            DegreeAbbr = model.Degree?.DegreeAbbr ?? "",
            DegreeName = model.Degree?.DegreeName ?? "",
            DegreeType = model.Degree?.DegreeType ?? "",
            DepartmentName = model.Degree?.Department?.DepartmentName ?? "",
            RequiredCredits = model.Degree?.RequiredCredits ?? "",
            Duration = model.Degree?.Duration ?? 0
        };
    }

    public static List<StudentListDTO>? ToStudentListDTO(this List<Models.Student>? models)
    {
        if (models == null) return null;

        if (models.Any() == false) return [];

        return (from model in models
               select new StudentListDTO
               {
                   StudentId = model.StudentId,
                   Address = model.Address,
                   FirstName = model.FirstName,
                   LastName = model.LastName,
                   Gender = model.Gender
               }).ToList();
    }

    public static Models.Student ToStudentModel(this UpdateAndAddStudentDTO dto)
    {
        return new Models.Student
        {
            StudentId = dto.StudentId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Gender = dto.Gender,
            DOB = dto.DOB,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Address = dto.Address,
            GuardianName = dto.GuardianName,
            AdmissionDate = dto.AdmissionDate,
            CurrentYear = dto.CurrentYear
        };
    }
}

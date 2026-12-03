namespace SCSIMS2.Web.Extensions;

public static class StudentExtensions
{
    public static UpdateAndAddStudentDTO? ToUpdateAndAddStudentDTO(this StudentDTO? datum)
    {
        if (datum == null) return null;

        return new UpdateAndAddStudentDTO
        {
            StudentId = datum.StudentId,
            FirstName = datum.FirstName,
            LastName = datum.LastName,
            Gender = datum.Gender,
            DOB = datum.DOB,
            PhoneNumber = datum.PhoneNumber,
            Email = datum.Email,
            Address = datum.Address,
            GuardianName = datum.GuardianName,
            AdmissionDate = datum.AdmissionDate,
            CurrentYear = datum.CurrentYear
        };
    }
}

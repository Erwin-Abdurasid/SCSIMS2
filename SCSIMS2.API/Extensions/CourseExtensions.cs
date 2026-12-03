namespace SCSIMS2.API.Extensions;

public static class CourseExtensions
{
    public static CourseDTO? ToCourseDTO(this Models.Course? model)
    {
        if (model == null) return null;

        return new CourseDTO
        {
            CourseName = "",
            Credits = ""
        };
    }

    public static List<CourseListDTO>? ToCourseListDTO(this List<Models.Course>? models)
    {
        if (models == null) return null;

        if (models.Count == 0) return [];

        return (from model in models
               select new CourseListDTO
               {
                   CourseId = model.CourseId,
                   CourseName = model.CourseName,
                   Credits = model.Credits,
                   CourseCode = model.CourseCode
               }).ToList();
    }
}

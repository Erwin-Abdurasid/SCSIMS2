namespace SCSIMS2.API.Extensions;

public static class GradeExtensions
{
    public static GradeDTO? ToGradeDTO(this Models.Grade? model)
    {
        if (model == null) return null;

        return new GradeDTO
        {
            ActualGrade = "",
            Semester = ""
        };
    }

    public static List<GradeListDTO>? ToGradeListDTO(this List<Models.Grade>? models)
    {
        if (models == null) return null;

        if (models.Count == 0) return [];

        return (from model in models
               select new GradeListDTO
               {
                   GradeId = model.GradeId,
                   ActualGrade = model.ActualGrade,
                   Semester = model.Semester,
                   GPA = model.GPA
               }).ToList();
    }
}

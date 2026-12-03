namespace SCSIMS2.API.Data;

public class AppDbContext : IdentityDbContext<Models.User>
{
    public DbSet<Models.Student> Students { get; set; }
    public DbSet<Models.Degree> Degrees { get; set; }
    public DbSet<Models.Department> Departments { get; set; }
    public DbSet<Models.Course> Courses { get; set; }
    public DbSet<Models.Enrollment> Enrollments { get; set; }
    public DbSet<Models.Grade> Grades { get; set; }
    public DbSet<Models.Attendance> Attendances { get; set; }
    public DbSet<Models.Fee> Fees { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Students = this.Set<Models.Student>();
        Degrees = this.Set<Models.Degree>();
        Departments = this.Set<Models.Department>();
        Courses = this.Set<Models.Course>();
        Enrollments = this.Set<Models.Enrollment>();
        Grades = this.Set<Models.Grade>();
        Attendances = this.Set<Models.Attendance>();
        Fees = this.Set<Models.Fee>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Models.Grade>(entity =>
        {
            entity.Property(p => p.GPA)
                .HasColumnType("decimal(2, 1)");
        });

        builder.Entity<Models.Fee>(entity =>
        {
            entity.Property(p => p.AmountDue)
                .HasColumnType("decimal(6, 2)");

            entity.Property(p => p.AmountPaid)
                .HasColumnType("decimal(6, 2)");
        });
    }
}

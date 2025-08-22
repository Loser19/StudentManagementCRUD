using Microsoft.EntityFrameworkCore;

namespace StudentManagement.Data
{
    public class StudentManageContext:DbContext
    {
        public StudentManageContext(DbContextOptions<StudentManageContext> options) : base(options)
        {
        }
        public DbSet<Models.Student> Student { get; set; } = default!;
        public DbSet<Models.Course> Course { get; set; } = default!;
        public DbSet<Models.Enrollment> Enrollment { get; set; } = default!;
        
    }
}

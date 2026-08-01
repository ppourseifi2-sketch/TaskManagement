using System.Data.Entity;
using TaskManagement.Model;

namespace TaskManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AppDbConnection")
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Projects> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
    }
}
using Microsoft.EntityFrameworkCore;

namespace DailyPlanner.Models
{
    public class TaskDbContext : DbContext
    {
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=dailyplanner.db");
        }
    }
}
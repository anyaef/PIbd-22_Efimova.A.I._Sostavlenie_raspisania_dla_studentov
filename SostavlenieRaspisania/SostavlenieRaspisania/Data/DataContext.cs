using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Entities;

namespace ProjectSchedule.Data;

public class DataContext : DbContext
{
    public DbSet<Auditorium> Auditoriums { get; set; }
    public DbSet<StudentGroup> StudentGroups { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Discipline> Disciplines { get; set; }
    public DbSet<Curriculum> Curriculums { get; set; }
    public DbSet<Schedule> Schedules { get; set; }

    public DataContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=ScheduleDB;Username=postgres;Password=a1s2d3f4");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Curriculum>()
            .HasOne<Discipline>().WithMany().HasForeignKey(c => c.DisciplineId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Curriculum>()
            .HasOne<StudentGroup>().WithMany().HasForeignKey(c => c.GroupId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Schedule>()
            .HasOne<Curriculum>().WithMany().HasForeignKey(s => s.CurriculumId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Schedule>()
            .HasOne<Teacher>().WithMany().HasForeignKey(s => s.TeacherId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Schedule>()
            .HasOne<Auditorium>().WithMany().HasForeignKey(s => s.AuditoriumId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Teacher>().Ignore(t => t.FullName);
        modelBuilder.Entity<Curriculum>().Ignore(c => c.DisciplineName);
        modelBuilder.Entity<Curriculum>().Ignore(c => c.GroupName);
        modelBuilder.Entity<Schedule>().Ignore(s => s.CurriculumName);
        modelBuilder.Entity<Schedule>().Ignore(s => s.TeacherName);
        modelBuilder.Entity<Schedule>().Ignore(s => s.AuditoriumName);
    }
}
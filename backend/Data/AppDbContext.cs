namespace backend.Data;

using backend.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// EF Core контекст проекта. Сущности и связи повторяют db/schema.sql из ЛР9:
/// таблицы и колонки в snake_case, CHECK по статусам, уникальные number/login/name,
/// индексы по status и discipline_id.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Slot> Slots => Set<Slot>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Discipline>(entity =>
        {
            entity.ToTable("disciplines");
            entity.Property(d => d.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(d => d.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
            entity.HasIndex(d => d.Name).IsUnique();
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");
            entity.Property(u => u.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(u => u.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
            entity.Property(u => u.Login).HasColumnName("login").IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).HasColumnName("password_hash").IsRequired();
            entity.Property(u => u.Role).HasColumnName("role").IsRequired().HasMaxLength(20);
            entity.HasIndex(u => u.Login).IsUnique();
            entity.HasCheckConstraint("users_role_check", "role IN ('Teacher', 'Student')");
        });

        modelBuilder.Entity<Slot>(entity =>
        {
            entity.ToTable("slots");
            entity.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(s => s.Number).HasColumnName("number").IsRequired().HasMaxLength(32);
            entity.Property(s => s.DateTime).HasColumnName("starts_at").IsRequired();
            entity.Property(s => s.Status).HasColumnName("status").IsRequired().HasMaxLength(20);
            entity.Property(s => s.DisciplineId).HasColumnName("discipline_id");
            entity.Property(s => s.TeacherId).HasColumnName("teacher_id");
            entity.Property(s => s.StudentId).HasColumnName("student_id");
            entity.Property(s => s.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            // Связи по словам из ЛР2: одна дисциплина — много слотов (1:N),
            // один преподаватель создаёт много слотов, один студент записан на много слотов.
            entity.HasOne<Discipline>()
                  .WithMany()
                  .HasForeignKey(s => s.DisciplineId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<AppUser>()
                  .WithMany()
                  .HasForeignKey(s => s.TeacherId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<AppUser>()
                  .WithMany()
                  .HasForeignKey(s => s.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(s => s.Number).IsUnique();
            entity.HasIndex(s => s.Status);
            entity.HasIndex(s => s.DisciplineId);
            entity.HasCheckConstraint("slots_status_check",
                "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            entity.HasCheckConstraint("slots_student_not_teacher",
                "student_id IS NULL OR student_id <> teacher_id");
        });
    }
}

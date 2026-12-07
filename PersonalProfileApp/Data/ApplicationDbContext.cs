using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PersonalProfileApp.Models;

namespace PersonalProfileApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FirstName = "Асыл", LastName = "Тлекулы", Specialty = "Информатика" },
            new Student { Id = 2, FirstName = "Айжан", LastName = "Сағындық", Specialty = "Бағдарламалық инженерия" },
            new Student { Id = 3, FirstName = "Дана", LastName = "Нұрлан", Specialty = "Ақпараттық жүйелер" },
            new Student { Id = 4, FirstName = "Ерлан", LastName = "Бекен", Specialty = "Компьютерлік ғылымдар" },
            new Student { Id = 5, FirstName = "Жанар", LastName = "Қали", Specialty = "Киберқауіпсіздік" },
            new Student { Id = 6, FirstName = "Марат", LastName = "Омар", Specialty = "Ақпараттық технологиялар" },
            new Student { Id = 7, FirstName = "Нұрсұлтан", LastName = "Әли", Specialty = "Информатика" },
            new Student { Id = 8, FirstName = "Сәуле", LastName = "Әбдікәрім", Specialty = "Бағдарламалық инженерия" },
            new Student { Id = 9, FirstName = "Темірлан", LastName = "Ибраев", Specialty = "Ақпараттық жүйелер" },
            new Student { Id = 10, FirstName = "Лаура", LastName = "Жұмабаева", Specialty = "Киберқауіпсіздік" },
            new Student { Id = 11, FirstName = "Қанат", LastName = "Ермек", Specialty = "Компьютерлік ғылымдар" },
            new Student { Id = 12, FirstName = "Маржан", LastName = "Серік", Specialty = "Ақпараттық технологиялар" }
        );
    }
}

using ConsoleLibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ConsoleLibraryApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=library.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
                new Genre(1, "Роман"),
                new Genre(2, "Детектив"),
                new Genre(3, "Фантастика"),
                new Genre(4, "Поэзия")
            );

            modelBuilder.Entity<Book>().HasData(
                new Book(1, 1, "Война и мир", 1225),
                new Book(2, 1, "Анна Каренина", 864),
                new Book(3, 2, "Десять негритят", 256),
                new Book(4, 3, "1984", 328),
                new Book(5, 3, "Автостопом по Галактике", 224),
                new Book(6, 4, "Евгений Онегин", 352),
                new Book(7, 2, "Убийство в Восточном экспрессе", 320),
                new Book(8, 3, "Дюна", 896),
                new Book(9, 4, "Мцыри", 128),
                new Book(10, 1, "Преступление и наказание", 672),
                new Book(11, 2, "Собака Баскервилей", 256),
                new Book(12, 4, "Бородино", 64)
            );
        }
    }
}
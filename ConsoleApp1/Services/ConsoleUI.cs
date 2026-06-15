using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ConsoleLibraryApp.Data;
using ConsoleLibraryApp.Models;

namespace ConsoleLibraryApp.Services
{
    /// <summary>
    /// Консольный интерфейс пользователя
    /// </summary>
    public class ConsoleUI
    {
        private readonly AppDbContext _context;

        public ConsoleUI(AppDbContext context)
        {
            _context = context;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║        УПРАВЛЕНИЕ БИБЛИОТЕКОЙ        ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine("║ 1 — Управление жанрами               ║");
                Console.WriteLine("║ 2 — Управление книгами               ║");
                Console.WriteLine("║ 3 — Отчёты                           ║");
                Console.WriteLine("║ 0 — Выход                            ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": ManageGenres(); break;
                    case "2": ManageBooks(); break;
                    case "3": ShowReports(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный пункт. Нажмите Enter..."); Console.ReadLine(); break;
                }
            }
        }

        // ==================== ЖАНРЫ ====================
        private void ManageGenres()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Управление жанрами ---");
                Console.WriteLine("1 — Показать все жанры");
                Console.WriteLine("2 — Добавить жанр");
                Console.WriteLine("3 — Редактировать жанр");
                Console.WriteLine("4 — Удалить жанр");
                Console.WriteLine("0 — Назад");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": ShowGenres(); break;
                    case "2": AddGenre(); break;
                    case "3": EditGenre(); break;
                    case "4": DeleteGenre(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверно. Нажмите Enter..."); Console.ReadLine(); break;
                }
            }
        }

        private void ShowGenres()
        {
            var genres = _context.Genres.OrderBy(g => g.Id).ToList();
            Console.WriteLine("\nСписок жанров:");
            foreach (var g in genres)
                Console.WriteLine($"  {g}");
            Console.WriteLine($"\nВсего: {genres.Count}");
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        private void AddGenre()
        {
            Console.Write("Название жанра: ");
            string name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Ошибка: название не может быть пустым.");
                Console.ReadLine();
                return;
            }
            var genre = new Genre { Name = name };
            _context.Genres.Add(genre);
            _context.SaveChanges();
            Console.WriteLine("Жанр добавлен.");
            Console.ReadLine();
        }

        private void EditGenre()
        {
            ShowGenres();
            Console.Write("Введите ID жанра для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadLine();
                return;
            }
            var genre = _context.Genres.Find(id);
            if (genre == null)
            {
                Console.WriteLine("Жанр не найден.");
                Console.ReadLine();
                return;
            }
            Console.Write($"Новое название (было: {genre.Name}): ");
            string newName = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(newName))
                genre.Name = newName;
            _context.SaveChanges();
            Console.WriteLine("Жанр обновлён.");
            Console.ReadLine();
        }

        private void DeleteGenre()
        {
            ShowGenres();
            Console.Write("Введите ID жанра для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadLine();
                return;
            }
            var genre = _context.Genres.Include(g => g.Books).FirstOrDefault(g => g.Id == id);
            if (genre == null)
            {
                Console.WriteLine("Жанр не найден.");
                Console.ReadLine();
                return;
            }
            if (genre.Books.Any())
            {
                Console.WriteLine($"Невозможно удалить жанр «{genre.Name}» — в нём есть книги.");
                Console.ReadLine();
                return;
            }
            Console.Write($"Удалить жанр «{genre.Name}»? (да/нет): ");
            if (Console.ReadLine()?.Trim().ToLower() == "да")
            {
                _context.Genres.Remove(genre);
                _context.SaveChanges();
                Console.WriteLine("Жанр удалён.");
            }
            Console.ReadLine();
        }

        // ==================== КНИГИ ====================
        private void ManageBooks()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Управление книгами ---");
                Console.WriteLine("1 — Показать все книги");
                Console.WriteLine("2 — Добавить книгу");
                Console.WriteLine("3 — Редактировать книгу");
                Console.WriteLine("4 — Удалить книгу");
                Console.WriteLine("0 — Назад");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": ShowBooks(); break;
                    case "2": AddBook(); break;
                    case "3": EditBook(); break;
                    case "4": DeleteBook(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверно. Нажмите Enter..."); Console.ReadLine(); break;
                }
            }
        }

        private void ShowBooks()
        {
            var books = _context.Books.Include(b => b.Genre).OrderBy(b => b.Title).ToList();
            Console.WriteLine("\nСписок книг:");
            foreach (var b in books)
                Console.WriteLine($"  [{b.Id}] {b.Title} | {b.Genre?.Name ?? "—"} | {b.Pages} стр.");
            Console.WriteLine($"\nВсего: {books.Count}");
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        private void AddBook()
        {
            var genres = _context.Genres.ToList();
            if (!genres.Any())
            {
                Console.WriteLine("Сначала добавьте хотя бы один жанр.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Доступные жанры:");
            foreach (var g in genres)
                Console.WriteLine($"  [{g.Id}] {g.Name}");

            Console.Write("ID жанра: ");
            if (!int.TryParse(Console.ReadLine(), out int genreId) || !genres.Any(g => g.Id == genreId))
            {
                Console.WriteLine("Неверный ID жанра.");
                Console.ReadLine();
                return;
            }

            Console.Write("Название книги: ");
            string title = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(title))
            {
                Console.WriteLine("Название не может быть пустым.");
                Console.ReadLine();
                return;
            }

            Console.Write("Количество страниц: ");
            if (!int.TryParse(Console.ReadLine(), out int pages) || pages <= 0)
            {
                Console.WriteLine("Введите положительное число.");
                Console.ReadLine();
                return;
            }

            try
            {
                var book = new Book { Title = title, Pages = pages, GenreId = genreId };
                _context.Books.Add(book);
                _context.SaveChanges();
                Console.WriteLine("Книга добавлена.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadLine();
        }

        private void EditBook()
        {
            ShowBooks();
            Console.Write("Введите ID книги для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadLine();
                return;
            }
            var book = _context.Books.Include(b => b.Genre).FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                Console.WriteLine("Книга не найдена.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"Текущие данные: {book.Title} | {book.Genre?.Name} | {book.Pages} стр.");
            Console.WriteLine("(оставьте пустым, чтобы не менять)");

            Console.Write($"Новое название [{book.Title}]: ");
            string newTitle = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(newTitle)) book.Title = newTitle;

            Console.Write($"Новый ID жанра (текущий {book.GenreId}): ");
            string genreInput = Console.ReadLine()?.Trim();
            if (int.TryParse(genreInput, out int newGenreId) && _context.Genres.Any(g => g.Id == newGenreId))
                book.GenreId = newGenreId;

            Console.Write($"Новое количество страниц [{book.Pages}]: ");
            string pagesInput = Console.ReadLine()?.Trim();
            if (int.TryParse(pagesInput, out int newPages) && newPages > 0)
            {
                try
                {
                    book.Pages = newPages;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Console.ReadLine();
                    return;
                }
            }

            _context.SaveChanges();
            Console.WriteLine("Данные обновлены.");
            Console.ReadLine();
        }

        private void DeleteBook()
        {
            ShowBooks();
            Console.Write("Введите ID книги для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadLine();
                return;
            }
            var book = _context.Books.Find(id);
            if (book == null)
            {
                Console.WriteLine("Книга не найдена.");
                Console.ReadLine();
                return;
            }
            Console.Write($"Удалить книгу «{book.Title}»? (да/нет): ");
            if (Console.ReadLine()?.Trim().ToLower() == "да")
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                Console.WriteLine("Книга удалена.");
            }
            Console.ReadLine();
        }

        // ==================== ОТЧЁТЫ ====================
        private void ShowReports()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Отчёты ---");
                Console.WriteLine("1 — Все книги с жанрами (JOIN)");
                Console.WriteLine("2 — Количество книг по жанрам (GROUP BY COUNT)");
                Console.WriteLine("3 — Среднее количество страниц по жанрам (GROUP BY AVG)");
                Console.WriteLine("0 — Назад");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": Report1(); break;
                    case "2": Report2(); break;
                    case "3": Report3(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверно. Нажмите Enter..."); Console.ReadLine(); break;
                }
            }
        }

        private void Report1()
        {
            var query = from b in _context.Books
                        join g in _context.Genres on b.GenreId equals g.Id
                        orderby b.Title
                        select new { b.Title, GenreName = g.Name, b.Pages };

            Console.Clear();
            Console.WriteLine("=== Все книги с жанрами ===\n");
            int i = 1;
            foreach (var item in query)
            {
                Console.WriteLine($"{i,3}. {item.Title,-30} | {item.GenreName,-15} | {item.Pages,4} стр.");
                i++;
            }
            Console.WriteLine($"\nВсего книг: {query.Count()}");
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        private void Report2()
        {
            var query = from b in _context.Books
                        join g in _context.Genres on b.GenreId equals g.Id
                        group b by g.Name into grp
                        orderby grp.Count() descending
                        select new { Genre = grp.Key, Count = grp.Count() };

            Console.Clear();
            Console.WriteLine("=== Количество книг по жанрам ===\n");
            foreach (var item in query)
                Console.WriteLine($"{item.Genre,-15} : {item.Count} книг(и)");
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        private void Report3()
        {
            var query = from b in _context.Books
                        join g in _context.Genres on b.GenreId equals g.Id
                        group b by g.Name into grp
                        orderby grp.Average(x => x.Pages) descending
                        select new { Genre = grp.Key, AvgPages = grp.Average(x => x.Pages) };

            Console.Clear();
            Console.WriteLine("=== Среднее количество страниц по жанрам ===\n");
            foreach (var item in query)
                Console.WriteLine($"{item.Genre,-15} : {item.AvgPages:F1} стр.");
            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleLibraryApp.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        private int _pages;
        public int Pages
        {
            get => _pages;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество страниц не может быть отрицательным.");
                _pages = value;
            }
        }

        [ForeignKey("Genre")]
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }

        public Book() { }
        public Book(int id, int genreId, string title, int pages)
        {
            Id = id;
            GenreId = genreId;
            Title = title;
            Pages = pages;
        }

        public override string ToString() => $"[{Id}] {Title} (жанр #{GenreId}, {Pages} стр.)";
    }
}
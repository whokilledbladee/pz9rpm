using System.ComponentModel.DataAnnotations;

namespace BookLibraryAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название книги обязательно")]
        [MaxLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Год издания обязателен")]
        [Range(1000, 2100, ErrorMessage = "Год должен быть между 1000 и 2100")]
        public int PublicationYear { get; set; }

        [Required(ErrorMessage = "ID автора обязателен")]
        public int AuthorId { get; set; }

        [MaxLength(50)]
        public string? ISBN { get; set; }

        public Author Author { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
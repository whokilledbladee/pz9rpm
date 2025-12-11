using System.ComponentModel.DataAnnotations;

namespace BookLibraryAPI.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя автора обязательно")]
        [MaxLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Фамилия автора обязательна")]
        [MaxLength(100, ErrorMessage = "Фамилия не должна превышать 100 символов")]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Биография не должна превышать 500 символов")]
        public string? Biography { get; set; }

        public DateTime? BirthDate { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();

        public string FullName => $"{FirstName} {LastName}";
    }
}
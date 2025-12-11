using BookLibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<LibraryContext>();

        context.Database.Migrate();

        if (!context.Authors.Any())
        {
            var authors = new List<Author>
            {
                new Author { FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Biography = "Русский писатель, мыслитель, философ." },
                new Author { FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Biography = "Русский писатель, мыслитель, философ и публицист." },
                new Author { FirstName = "Антон", LastName = "Чехов", BirthDate = new DateTime(1860, 1, 29), Biography = "Русский писатель, прозаик, драматург." },
                new Author { FirstName = "Александр", LastName = "Пушкин", BirthDate = new DateTime(1799, 6, 6), Biography = "Русский поэт, драматург и прозаик." },
                new Author { FirstName = "Николай", LastName = "Гоголь", BirthDate = new DateTime(1809, 4, 1), Biography = "Русский прозаик, драматург, поэт, критик, публицист." }
            };

            context.Authors.AddRange(authors);
            context.SaveChanges();

            // Создаём книги
            var books = new List<Book>
            {
                new Book { Title = "Война и мир", Description = "Роман-эпопея Льва Толстого", PublicationYear = 1869, AuthorId = 1 },
                new Book { Title = "Анна Каренина", Description = "Роман Льва Толстого", PublicationYear = 1877, AuthorId = 1 },
                new Book { Title = "Преступление и наказание", Description = "Роман Фёдора Достоевского", PublicationYear = 1866, AuthorId = 2 },
                new Book { Title = "Идиот", Description = "Роман Фёдора Достоевского", PublicationYear = 1869, AuthorId = 2},
                new Book { Title = "Вишнёвый сад", Description = "Пьеса Антона Чехова", PublicationYear = 1904, AuthorId = 3},
                new Book { Title = "Дама с собачкой", Description = "Рассказ Антона Чехова", PublicationYear = 1899, AuthorId = 3},
                new Book { Title = "Евгений Онегин", Description = "Роман в стихах Александра Пушкина", PublicationYear = 1833, AuthorId = 4},
                new Book { Title = "Капитанская дочка", Description = "Роман Александра Пушкина", PublicationYear = 1836, AuthorId = 4},
                new Book { Title = "Мёртвые души", Description = "Поэма Николая Гоголя", PublicationYear = 1842, AuthorId = 5},
                new Book { Title = "Ревизор", Description = "Комедия Николая Гоголя", PublicationYear = 1836, AuthorId = 5}
            };

            context.Books.AddRange(books);
            context.SaveChanges();

            Console.WriteLine("база данных создана и заполнена тестовыми данными");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ошибка при создании БД: {ex.Message}");
    }
}

app.Run();
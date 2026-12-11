using System.Collections.ObjectModel;
using Latypova_Alina_BAI24_Blazor.Models;

namespace Latypova_Alina_BAI24_Blazor.Services
{
    public class InMemoryBookService : IBookService
    {
        private readonly object _lock = new();

        public ObservableCollection<Book> Books { get; } = new()
        {
            new Book
            {
                Id = 1,
                Title = "Чистый код",
                Author = "Роберт Мартин",
                Year = 2008,
                Genre = "Программирование"
            },
            new Book
            {
                Id = 2,
                Title = "CLR via C#",
                Author = "Джеффри Рихтер",
                Year = 2012,
                Genre = "Программирование"
            },
            new Book
            {
                Id = 3,
                Title = "1984",
                Author = "Джордж Оруэлл",
                Year = 1949,
                Genre = "Антиутопия"
            }
        };

        public Book? GetById(int id)
        {
            lock (_lock)
            {
                return Books.FirstOrDefault(b => b.Id == id);
            }
        }

        public void Add(Book book)
        {
            lock (_lock)
            {
                book.Id = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;
                Books.Add(book);
            }
        }

        public void Delete(int id)
        {
            lock (_lock)
            {
                var book = Books.FirstOrDefault(b => b.Id == id);

                if (book != null)
                {
                    Books.Remove(book);
                }
            }
        }
    }
}

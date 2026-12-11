using System.Collections.ObjectModel;
using Latypova_Alina_BAI24_Blazor.Models;

namespace Latypova_Alina_BAI24_Blazor.Services
{
    public interface IBookService
    {
        ObservableCollection<Book> Books { get; }
        Book? GetById(int id);
        void Add(Book book);
        void Delete(int id);
    }
}

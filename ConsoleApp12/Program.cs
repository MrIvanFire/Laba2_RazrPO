using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp12.Class1;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library { Name = "Омская Библиотека" };
            Book book1 = new Book { Title = "Как Стать сварщиком в 30 лет" };
            Author author = new Author { Fio = "Иван Ж.", Age = 18 };
            book1.AddAuthor(author);
            author.WriteBook(book1);
            Reader reader1 = library.CreateReader("Максим И.", 20);
            LibraryGuy libraryGuy = library.AcceptNewLibraryGuy("Глушакова Е. Е. ", 35, 5);
            libraryGuy.GiveBook(book1, reader1);
            ILibrary person = reader1;
            person.TakeBook(book1);
        }
    }
}

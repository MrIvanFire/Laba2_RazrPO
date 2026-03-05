using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp12.Class1;

namespace ConsoleApp12
{
    internal class Class1
    {
        public interface ILibrary
        {
            void TakeBook(Book book);
        }


        public class Book
        {
            private string title;
            public List<Author> Authors;
            public string Title
            {
                get => title;
                set => title = value ?? "Название у книжки потерялася(((";
            }
            public void AddAuthor(Author author)
            {
                if (Authors == null)
                    Authors = new List<Author>();
                Authors.Add(author);
                Console.WriteLine($"{author.Fio} теперь автор книжки '{Title}'");
            }
        }
        public class Person : ILibrary
        {
            private string fio;
            private int age;

            public string Fio
            {
                get { return fio; }
                set { fio = value ?? "Аноним"; }
            }
            public int Age
            {
                get { return age; }
                set { age = value > 0 ? value : 18; }
            }
            public virtual void TakeBook(Book book)
            {
                Console.WriteLine($"{Fio} Взял книжку'{book.Title}'");
            }
        }
        public class Reader : Person
        {
            private List<Book> books = new List<Book>(); 

            public List<Book> Books
            {
                get => books;
                set => books = value ?? new List<Book>();
            } 
            public override void TakeBook(Book book)
            {
                base.TakeBook(book);
                books.Add(book);
            }
        }
        public class LibraryGuy : Person
        {
            private int experience;

            public int Experience
            {
                get => experience;
                set => experience = value >= 0 ? value : 0;
            }
            public void GiveBook(Book book, Reader reader)
            {
                Console.WriteLine($"{Fio} выдал книгу с названием '{book.Title}' читателю {reader.Fio}");
                reader.TakeBook(book);
            }
        }

        public class Author : Person
        {
            private List<Book> books = new List<Book>();  

            public List<Book> Books
            {
                get => books;
                set => books = value ?? new List<Book>();
            }
            public void WriteBook(Book book)
            {
                books.Add(book);
                Console.WriteLine($"{Fio} написал книгу '{book.Title}'");
            }
        }

        public class Library
        {
            private string name;
            private List<Reader> readers = new List<Reader>();  
            public string Name
            {
                get => name;
                set => name = value ?? "Библиотека";
            }
            public Reader CreateReader(string fio, int age)
            {
                Reader reader = new Reader
                {
                    Fio = fio,
                    Age = age
                };
                readers.Add(reader);
                Console.WriteLine($"В библиотеку под наименованием '{Name}' был добавлен новый читатель, его фио: {fio}");
                return reader;
            }
            public LibraryGuy AcceptNewLibraryGuy (string fio, int age, int experience)
            {
                LibraryGuy libraryGuy = new LibraryGuy
                {
                    Fio = fio,
                    Age = age,
                    Experience = experience
                };
                Console.WriteLine($"В библиотеку под наименованием '{Name}' нанят новый библиотекарь, его фио: {fio}");
                return libraryGuy;
            }
        }
    }
}

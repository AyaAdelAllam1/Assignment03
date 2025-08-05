using System;
using System.Collections.Generic;

namespace Assignment03
{
    // Step 1: Book Class
    public class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }
    }

    // Step 2: User-defined delegate
    public delegate string MyStringDelegate(Book b);   // (a)

    public class BookFunctions
    {
        public string GetTitle(Book b)
        {
            return b.Title;
        }

        public string GetISBN(Book b)
        {
            return b.ISBN;
        }

        public string GetPublicationDate(Book b)
        {
            return b.PublicationDate.ToShortDateString();
        }
    }

    public class LibraryEngine
    {
        public void ProcessBooks(List<Book> bookList)
        {
            BookFunctions helper = new BookFunctions();

            // a. Using User Defined Delegate
            MyStringDelegate fPtr = helper.GetTitle;
            Console.WriteLine("a. Using User Defined Delegate:");
            foreach (Book b in bookList)
                Console.WriteLine(fPtr(b));

            // b. Using Built-in Delegate (Func<T, TResult>)
            Func<Book, string> builtInDelegate = helper.GetTitle;
            Console.WriteLine("\nb. Using Built-in Delegate:");
            foreach (Book b in bookList)
                Console.WriteLine(builtInDelegate(b));

            // c. Using Anonymous Method
            MyStringDelegate getIsbn = delegate (Book b)
            {
                return b.ISBN;
            };
            Console.WriteLine("\nc. Using Anonymous Method:");
            foreach (Book b in bookList)
                Console.WriteLine(getIsbn(b));

            // d. Using Lambda Expression
            Func<Book, string> getPubDate = (Book b) => b.PublicationDate.ToShortDateString();
            Console.WriteLine("\nd. Using Lambda Expression:");
            foreach (Book b in bookList)
                Console.WriteLine(getPubDate(b));
        }
    }

    class Program
    {
        static void Main()
        {
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Basics", ISBN = "123456", PublicationDate = new DateTime(2020, 1, 1) },
                new Book { Title = "Advanced C#", ISBN = "789012", PublicationDate = new DateTime(2021, 6, 15) }
            };

            LibraryEngine engine = new LibraryEngine();
            engine.ProcessBooks(books);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS_Task
{
    internal abstract class AbstractPerson : IPrint
    {
        public int Id { get; set; }
        public string Name { get; set; }

        List<Book> BorrowedBooks = new List<Book>();
        protected AbstractPerson(int id, string name)
        {
            Id = id;
            Name= name;
        }
        public abstract void DisplayInfo();

        public void BorrowBook(Book book)
        {
            if (book.IsAvailable) {
                BorrowedBooks.Add(book);
                book.IsAvailable = false;
                Console.WriteLine("Book is borrowed Successfully!");
            }
            else
            {
                Console.WriteLine("Sorry ,this book is not Available!");
            }
        }

        public void ReturnBook(Book book)
        {
            var b = BorrowedBooks.FirstOrDefault(b=> b.Id==book.Id);
            if (b is not null){
                BorrowedBooks.Remove(b);
                b.IsAvailable = true;
                Console.WriteLine("Book is returned Successfully!");
            }
            else
            {
                Console.WriteLine("Book Not Found!");
            }

        }

        public void DisplayBorrowedBooks()
        {
            if (BorrowedBooks.Any())
            {
                foreach (Book book in BorrowedBooks)
                {
                    book.DisplayInfo();
                }
            }
            else
            {
                Console.WriteLine("No books have been borrowed by this person yet!");
            }
        }
    
        
    }

}

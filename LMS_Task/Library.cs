using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LMS_Task
{
    internal class Library
    {
        List<AbstractPerson> Members= new List<AbstractPerson>();

        List<Book> Books = new List<Book>();

        public void AddBook(Book book)
        {
            Books.Add(book);
            Console.WriteLine("The book has been added successfully!");
        }

        public void AddMember(AbstractPerson member){
            Members.Add(member);
            Console.WriteLine("The member has been added successfully!");
        }

        public Book FindBookById(int id)
        {
            var book= Books.FirstOrDefault(b => b.Id == id);
            return book;
        }
        
        public AbstractPerson FindMemberById(int id)
        {
            AbstractPerson person = Members.FirstOrDefault(m => m.Id == id);
            return person;
        }

        public void DisplayAllBooks()
        {
            if (Books.Any())
            {
                foreach (Book book in Books)
                {
                    book.DisplayInfo();
                }
            }
            else
            {
                Console.WriteLine("There are no books in the library yet!");
            }

        }

        public void DisplayAllMembers()
        {
            if (Members.Any())
            {
                foreach (AbstractPerson person in Members)
                {
                    person.DisplayInfo();
                }
            }
            else
            {
                Console.WriteLine("There are no Members Added to the library yet!");
            }
        }

 
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS_Task
{
    internal class Member : AbstractPerson
    {
        public Member(int id, string Name) : base(id, Name) { }
        
        public override void DisplayInfo()
        {
            Console.WriteLine("Member Information:");
            Console.WriteLine($"Id:{Id} | Name:{Name}.");
            Console.WriteLine($"Borrowed Books: ");
            DisplayBorrowedBooks();
            Console.WriteLine("---------------------------------------------");
        }
    }
}

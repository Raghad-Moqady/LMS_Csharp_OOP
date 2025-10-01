using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS_Task
{
    internal class Book : IPrint
    {
        
        public int Id {  get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Book(int id, string title, string autherName) {
            Id= id;
            Title= title;
            AuthorName= autherName;
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"Id:{Id} | Title:{Title} | AuthorName:{AuthorName} | IsAvailable: {(IsAvailable ? "Yes" : "No")}");
        }
    }
}

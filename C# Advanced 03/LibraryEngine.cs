using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_03
{

    public delegate string BookDelegate(Book B); 
    internal class LibraryEngine
    {
        public static void ProcessBooks(List<Book> books, BookDelegate  fptr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fptr(book));
            }
        }
        public static void ProcessBookses(List<Book> books,   Func<Book , string> fptr)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(fptr(book));
            }



        }
    }                 
}

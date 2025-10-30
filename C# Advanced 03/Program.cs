using static System.Reflection.Metadata.BlobBuilder;

namespace C__Advanced_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("30", "C# Advanced", new string[] { "khaled mahmoud" }, new DateTime(2020, 10, 30), 200),
                new Book("31", "python", new string[] { "ali ahmed" }, new DateTime(2025, 5, 15), 150),
                new Book("32", "java", new string[] { "elzero" }, new DateTime(2025, 3, 20), 180)
            };
            //foreach (var book in books)
            //{
            //    Console.WriteLine(book);
            //}

            //BookDelegate getTitle = BookFunctions.GetTitle;
            //BookDelegate getAuthors = BookFunctions.GetAuthors;
            //BookDelegate getPrice = BookFunctions.GetPrice;

            //Console.WriteLine(" the title:");

            //LibraryEngine.ProcessBooks(books, getTitle);

            //Console.WriteLine(" the authors:");
            //LibraryEngine.ProcessBooks(books, getAuthors);

            //Console.WriteLine("the price:");
            //LibraryEngine.ProcessBooks(books, getPrice);

            //Func<Book, string> getTitleFunc = BookFunctions.GetTitle;
            //LibraryEngine.ProcessBooks(books, getTitleFunc);

            //LibraryEngine.ProcessBookses(books, delegate (Book book)
            //{
            //    return book.ISBN;  
            //} );

            LibraryEngine.ProcessBooks(books, book => book.PublicationDate.ToString());
        }
    }
}

namespace HWTumakov.BookShelf
{
    internal class BookShelf
    {
        private List<Book> books = new List<Book>();
        public BookShelf() 
        {
            books = new List<Book>();
        }
        public void Add(Book book)
        {
            books.Add(book);
        }
        public delegate int BookDelegate(Book book1, Book book2);
        public static int ByName(Book book1, Book book2)
        {
            return string.Compare(book1.Name, book2.Name);
        }

        public static int ByAuthor(Book book1, Book book2)
        {
            return string.Compare(book1.Author, book2.Author);
        }

        public static int ByPublisher(Book book1, Book book2)
        {
            return string.Compare(book1.Publisher, book2.Publisher);
        }
        public List<Book> Sort(BookDelegate Method)
        {
            books.Sort((book1, book2) => Method(book1, book2));
            return books;
        }
        public void Write()
        {
            foreach (Book book in books)
            {
                book.Write();
            }
        }
    }
}

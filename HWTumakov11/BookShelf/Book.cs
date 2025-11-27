using System.Security.Cryptography.X509Certificates;

namespace HWTumakov.BookShelf
{
    internal class Book
    {
        public string Name;
        public string Author;
        public string Publisher;
        public Book(string name, string author, string publisher) 
        {
            Name = name;
            Author = author;
            Publisher= publisher;
        }
        public void Write()
        {
            Console.WriteLine($"название {Name}, автор {Author}, публикатор {Publisher}");
        }
    }
}

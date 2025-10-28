using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    public class BookFunctions
    {
        public static string GetTile(Book b)
        {
            return b.Title;
        }
        public static string GetAuthors(Book b)
        {
            return string.Join(",", b.Authors);
        }
        public static string GetPrice(Book b)
        {
            return b.Price.ToString();
        }
        public static string GetISBN(Book b)
        {
            return b.ISBN;
        }
        public static string GetDate(Book b)
        {
            return b.PublicationDate.ToString();
        }
    }
}

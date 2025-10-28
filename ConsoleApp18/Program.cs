using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Assignment 3
            #region c_Implementation           
            //Func<Book, string> fptr = delegate (Book b) { return b.ISBN; };
            //Book book = new Book("1", "a", new string[] { "Ahmad", "Mohammad" }, DateTime.Now, 200m); ;
            //string p = fptr(book); Console.WriteLine(p);
            #endregion

            #region d_Implementation
            //Func<Book, string> fptr = (b) => b.PublicationDate.ToString();
            //Book bc = new Book("1", "a", new string[] { "Ahmad", "Mohammad" }, DateTime.Now, 200m);
            //string s = fptr(bc); Console.WriteLine(s);
            #endregion
        }
    }
}

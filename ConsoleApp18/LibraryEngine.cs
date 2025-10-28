using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18
{
    public delegate string BookPtr(Book b);
    internal class LibraryEngine
    {
        #region a
        //public static void ProcessBooks(List<Book> blist, BookPtr Fptr)
        //{
        //    foreach(Book b  in blist)
        //    {
        //        Console.WriteLine(Fptr(b));
        //    }
        //}
        #endregion

        #region b
        //public static void ProcessBooks(List<Book> blist, Func<Book, string> Fptr)
        //{
        //    foreach (Book b in blist)
        //    {
        //        Console.WriteLine(Fptr(b));
        //    }
        //}
        #endregion
    }
}

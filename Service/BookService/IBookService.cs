using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Service.BookService
{
    internal interface IBookService
    {
        void AddBooks(Book books);
        void EditBooks(Book books);
        void DeleteBooks(int id);
        List<Book> ViewAllBooks();
        List<Book> SearchBooks(string searchParam);

    }
}

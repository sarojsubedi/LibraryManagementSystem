using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Service
{
    internal interface IBookServices
    {
        void AddBooks(Books books);
        void EditBooks(Books books);
        void DeleteBooks(int id);
        List<Books> ViewAllBooks();
        List<Books> SearchBooks(string searchParam);

    }
}

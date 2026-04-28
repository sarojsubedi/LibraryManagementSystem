using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Service.BorrowService
{
    public interface IBorrowService
    {
        void BorrowBooks(int bookId, int memberId);
        DateTime DueDateManagement(int bookId, DateTime dueDate);
        double BorrowFine(int bookId, int memberId, int noOfDaysExceeded);
        void ReturnBook(int bookId, int memberId);
    }
}

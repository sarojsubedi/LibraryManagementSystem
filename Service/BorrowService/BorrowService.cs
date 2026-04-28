namespace LibraryManagementSystem.Service.BorrowService
{
    public class BorrowService : IBorrowService
    {
        public void BorrowBooks(int bookId, int memberId)
        {
            throw new NotImplementedException();
        }

        public double BorrowFine(int bookId, int memberId, int noOfDaysExceeded)
        {
            throw new NotImplementedException();
        }

        public DateTime DueDateManagement(int bookId, DateTime dueDate)
        {
            throw new NotImplementedException();
        }

        public void ReturnBook(int bookId, int memberId)
        {
            throw new NotImplementedException();
        }
    }
}

using LibraryManagementSystem.Model.Report;

namespace LibraryManagementSystem.Service.ReportService
{
    public interface IReportService
    {
        List<BorrowedReport> GetCurrentlyBorrowedBooksReport(BorrowedReportFilter borrowedReportFilter);
        void GetOverDueBooksReport();
        void HistoryOfStudentsReport();
    }
}

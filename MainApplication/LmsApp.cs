using LibraryManagementSystem.Service.BookService;
using LibraryManagementSystem.Service.BorrowService;
using LibraryManagementSystem.Service.MemberService;
using LibraryManagementSystem.Service.ReportService;

namespace LibraryManagementSystem.MainApplication
{
    public class LmsApp: ILmsApp
    {
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IBorrowService _borrowService;
        private readonly IReportService _reportService;
        public LmsApp(IBookService bookService, IMemberService memberService, IBorrowService borrowService, IReportService reportService)
        {
            _bookService = bookService;
            _memberService = memberService;
            _borrowService = borrowService;
            _reportService = reportService;
        }

        public void Run()
        {
            throw new NotImplementedException();
        }
    }
}

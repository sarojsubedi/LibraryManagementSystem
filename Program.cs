using LibraryManagementSystem.Service.BookService;
using LibraryManagementSystem.Service.BorrowService;
using LibraryManagementSystem.Service.MemberService;
using LibraryManagementSystem.Service.ReportService;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<IBookService, BookService>();
services.AddSingleton<IBorrowService, BorrowService>();
services.AddSingleton<IMemberService, MemberService>();
services.AddSingleton<IReportService, ReportService>();
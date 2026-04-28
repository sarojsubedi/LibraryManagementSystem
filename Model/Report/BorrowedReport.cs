using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Model.Report
{
    public class BorrowedReport
    {
        public string MemberName { get; set; }
        public string MemberPhoneNumber { get; set; }
        public string MembershipType { get; set; }
        public List<BorrowedBookDetail> BorrowedBooksDetails { get; set; }

 

        public class BorrowedBookDetail
        {
            public string BookName { get; set; }
            public string BookIsbn { get; set; }

            public DateTime IssuedDate { get; set; }
            public DateTime DueDate { get; set; }
            public int DueDays { get; set; }
            public double DueFine { get; set; }
        }


    }
}

using LibraryManagementSystem.Model.Shared;

public class Member: LmsShared
{
    public int MemberId { get; set;  }
    public string Phone { get; set; }
    public string Author { get; set; }
    public string Isbn { get; set; }
}
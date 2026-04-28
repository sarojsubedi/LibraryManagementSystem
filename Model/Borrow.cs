using LibraryManagementSystem.Model.Shared;

public class Borrow: LmsShared
{
    public int RecordId { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
}
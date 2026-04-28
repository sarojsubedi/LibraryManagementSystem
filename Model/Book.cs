using LibraryManagementSystem.Model.Shared;
/// <summary>
/// Book ko class
/// </summary>
public class Book: LmsShared 
{
    public int BookId { get; set; }
    public string BookName { get; set; }
    public string Author { get; set; }
    public string Publication { get; set; }
    public string Category { get; set; }
    public int Edition { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int PublishedYear { get; set; }
    public int Isbn { get; set; }
    public int NoOfPages { get; set; }
    public string Status { get; set; }

}
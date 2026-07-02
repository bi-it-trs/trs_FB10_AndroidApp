namespace FerienPlausch.Models;

public class ActivityRating
{
    public int ActivityId { get; set; }
    public int Stars { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
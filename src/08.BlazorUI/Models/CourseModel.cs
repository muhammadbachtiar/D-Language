
public class CourseModel
{
    public int Id { get; set; }
    public string Image { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    // ----- Inherit nanti -----
    public DateTime Schedule { get; set; }
    public double Price { get; set; }
    public bool IsSelected { get; set; }
}
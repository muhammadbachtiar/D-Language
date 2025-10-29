namespace MyApp.BlazorUI.Models;
public class CartItemModel : CourseModel
{
    public int CourseId { get; set; }
    public int ScheduleId { get; set; }
    public bool IsSelected { get; set; }
}
namespace MyApp.BlazorUI.Models;

public class AddPaymentModel
{
    public string Title { get; set; } = "";

    public string ImageUrl { get; set; } = "";

    public bool IsActive { get; set; } = true;
}

public class EditPaymentModel 
{
    public int Id { get; set; }

    public string Title { get; set; } = ""; 

    public string ImageUrl { get; set; } = ""; 

    public bool IsActive { get; set; }
}
namespace AspCoreFirstApp.ViewModels;

public class RentalDetailsVm
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime RentedAt { get; set; }
    public string CustomerName { get; set; } = "";
    public string? CustomerEmail { get; set; }
}

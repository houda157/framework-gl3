namespace AspCoreFirstApp.Models.ViewModel;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Customer> Customers { get; set; } = new();

    // From MongoDB
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public string? ReviewsError { get; set; }
}

using System;

namespace AspCoreFirstApp.Models.ViewModel;

public class MovieCustomerViewModel
{
public Movie Movie { get; set; }
public List<Customer> Customers { get; set; }
}

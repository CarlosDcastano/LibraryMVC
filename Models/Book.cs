
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LibraryMVC.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int Stock { get; set; }
    public DateTime EntryDate { get; set; } = DateTime.Now;

    [ValidateNever]
    public ICollection<Loan> Loans { get; set; } = null!;
}
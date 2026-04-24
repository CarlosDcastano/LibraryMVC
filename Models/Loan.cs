using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LibraryMVC.Models;

public enum LoanStatus { Active, Returned }

public class Loan
{
    public int Id { get; set; }
    public DateTime LoanDate { get; set; } = DateTime.Now;
    public DateTime? ReturnDate { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;

    public int UserId { get; set; }
    public int BookId { get; set; }

    [ValidateNever]
    public User User { get; set; } = null!;

    [ValidateNever]
    public Book Book { get; set; } = null!;
}
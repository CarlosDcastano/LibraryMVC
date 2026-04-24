
using LibraryMVC.Models;
using LibraryMVC.Response;

namespace LibraryMVC.Interfaces;

public interface ILoanService
{
    Task<ServiceResponse<IEnumerable<Loan>>> GetAllAsync();
    Task<ServiceResponse<Loan>> GetByIdAsync(int id);
    Task<ServiceResponse<Loan>> CreateAsync(Loan loan);
    Task<ServiceResponse<Loan>> UpdateAsync(Loan loan);
    Task<ServiceResponse<bool>> DeleteAsync(int id);
}
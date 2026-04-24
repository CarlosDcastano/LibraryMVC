
using LibraryMVC.Models;
using LibraryMVC.Response;

namespace LibraryMVC.Interfaces;

public interface IBookService
{
    Task<ServiceResponse<IEnumerable<Book>>> GetAllAsync();
    Task<ServiceResponse<Book>> GetByIdAsync(int id);
    Task<ServiceResponse<Book>> CreateAsync(Book book);
    Task<ServiceResponse<Book>> UpdateAsync(Book book);
    Task<ServiceResponse<bool>> DeleteAsync(int id);
}
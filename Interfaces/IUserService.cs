
using LibraryMVC.Models;
using LibraryMVC.Response;

namespace LibraryMVC.Interfaces;

public interface IUserService
{
    Task<ServiceResponse<IEnumerable<User>>> GetAllAsync();
    Task<ServiceResponse<User>> GetByIdAsync(int id);
    Task<ServiceResponse<User>> CreateAsync(User user);
    Task<ServiceResponse<User>> UpdateAsync(User user);
    Task<ServiceResponse<bool>> DeleteAsync(int id);
}
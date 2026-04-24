
using LibraryMVC.Data;
using LibraryMVC.Interfaces;
using LibraryMVC.Models;
using LibraryMVC.Response;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<IEnumerable<User>>> GetAllAsync()
    {
        var response = new ServiceResponse<IEnumerable<User>>();
        response.Data = await _context.Users.ToListAsync();
        response.Message = "Users retrieved successfully";
        return response;
    }

    public async Task<ServiceResponse<User>> GetByIdAsync(int id)
    {
        var response = new ServiceResponse<User>();
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            response.Success = false;
            response.Message = "User not found";
            return response;
        }

        response.Data = user;
        response.Message = "User retrieved successfully";
        return response;
    }

    public async Task<ServiceResponse<User>> CreateAsync(User user)
    {
        var response = new ServiceResponse<User>();
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        response.Data = user;
        response.Message = "User created successfully";
        return response;
    }

    public async Task<ServiceResponse<User>> UpdateAsync(User user)
    {
        var response = new ServiceResponse<User>();

        var exists = await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == user.Id);

        if (!exists)
        {
            response.Success = false;
            response.Message = "User not found";
            return response;
        }

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        response.Data = user;
        response.Message = "User updated successfully";
        return response;
    }

    public async Task<ServiceResponse<bool>> DeleteAsync(int id)
    {
        var response = new ServiceResponse<bool>();
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            response.Success = false;
            response.Message = "User not found";
            return response;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        response.Data = true;
        response.Message = "User deleted successfully";
        return response;
    }
}
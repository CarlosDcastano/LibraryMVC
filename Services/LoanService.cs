// Services/LoanService.cs
using LibraryMVC.Data;
using LibraryMVC.Interfaces;
using LibraryMVC.Models;
using LibraryMVC.Response;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Services;

public class LoanService : ILoanService
{
    private readonly AppDbContext _context;

    public LoanService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<IEnumerable<Loan>>> GetAllAsync()
    {
        var response = new ServiceResponse<IEnumerable<Loan>>();
        response.Data = await _context.Loans
            .Include(l => l.User)
            .Include(l => l.Book)
            .ToListAsync();
        response.Message = "Loans retrieved successfully";
        return response;
    }

    public async Task<ServiceResponse<Loan>> GetByIdAsync(int id)
    {
        var response = new ServiceResponse<Loan>();
        var loan = await _context.Loans
            .Include(l => l.User)
            .Include(l => l.Book)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan == null)
        {
            response.Success = false;
            response.Message = "Loan not found";
            return response;
        }

        response.Data = loan;
        response.Message = "Loan retrieved successfully";
        return response;
    }

    public async Task<ServiceResponse<Loan>> CreateAsync(Loan loan)
    {
        var response = new ServiceResponse<Loan>();
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        response.Data = loan;
        response.Message = "Loan created successfully";
        return response;
    }

    public async Task<ServiceResponse<Loan>> UpdateAsync(Loan loan)
    {
        var response = new ServiceResponse<Loan>();

        var exists = await _context.Loans
            .AsNoTracking()
            .AnyAsync(l => l.Id == loan.Id);

        if (!exists)
        {
            response.Success = false;
            response.Message = "Loan not found";
            return response;
        }

        _context.Loans.Update(loan);
        await _context.SaveChangesAsync();

        response.Data = loan;
        response.Message = "Loan updated successfully";

        return response;
    }

    public async Task<ServiceResponse<bool>> DeleteAsync(int id)
    {
        var response = new ServiceResponse<bool>();
        var loan = await _context.Loans.FindAsync(id);

        if (loan == null)
        {
            response.Success = false;
            response.Message = "Loan not found";
            return response;
        }

        _context.Loans.Remove(loan);
        await _context.SaveChangesAsync();
        response.Data = true;
        response.Message = "Loan deleted successfully";
        return response;
    }
}
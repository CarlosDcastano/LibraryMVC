// Services/BookService.cs
using LibraryMVC.Data;
using LibraryMVC.Interfaces;
using LibraryMVC.Models;
using LibraryMVC.Response;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<IEnumerable<Book>>> GetAllAsync()
    {
        var response = new ServiceResponse<IEnumerable<Book>>();
        response.Data = await _context.Books.ToListAsync();
        response.Message = "Books retrieved successfully";
        return response;
    }

    public async Task<ServiceResponse<Book>> GetByIdAsync(int id)
    {
        var response = new ServiceResponse<Book>();
        var book = await _context.Books.FindAsync(id);

        if (book == null)
        {
            response.Success = false;
            response.Message = "Book not found";
            return response;
        }

        response.Data = book;
        response.Message = "Book retrieved successfully";
        return response;
    }

    public async Task<ServiceResponse<Book>> CreateAsync(Book book)
    {
        var response = new ServiceResponse<Book>();
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        response.Data = book;
        response.Message = "Book created successfully";
        return response;
    }

    public async Task<ServiceResponse<Book>> UpdateAsync(Book book)
    {
        var response = new ServiceResponse<Book>();

        var exists = await _context.Books.AsNoTracking().AnyAsync(b => b.Id == book.Id);

        if (!exists)
        {
            response.Success = false;
            response.Message = "Book not found";
            return response;
        }

        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        response.Data = book;
        response.Message = "Book updated successfully";
        return response;
    }

    public async Task<ServiceResponse<bool>> DeleteAsync(int id)
    {
        var response = new ServiceResponse<bool>();
        var book = await _context.Books.FindAsync(id);

        if (book == null)
        {
            response.Success = false;
            response.Message = "Book not found";
            return response;
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        response.Data = true;
        response.Message = "Book deleted successfully";
        return response;
    }
}
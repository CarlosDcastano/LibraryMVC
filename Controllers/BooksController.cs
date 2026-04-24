
using LibraryMVC.Interfaces;
using LibraryMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    
    public async Task<IActionResult> Index()
    {
        var response = await _bookService.GetAllAsync();
        return View(response.Data);
    }

    
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .Select(x => new { x.Key, x.Value.Errors })
                .ToList();

            foreach (var error in errors)
            {
                Console.WriteLine($"Campo: {error.Key}");
                foreach (var e in error.Errors)
                    Console.WriteLine($"  Error: {e.ErrorMessage}");
            }

            return View(book);
        }

        await _bookService.CreateAsync(book);
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _bookService.GetByIdAsync(id);
        if (!response.Success)
            return NotFound();

        return View(response.Data);
    }

    
    [HttpPost]
    public async Task<IActionResult> Edit(Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        await _bookService.UpdateAsync(book);
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _bookService.GetByIdAsync(id);
        if (!response.Success)
            return NotFound();

        return View(response.Data);
    }

   
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _bookService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
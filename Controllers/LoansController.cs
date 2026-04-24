// Controllers/LoansController.cs
using LibraryMVC.Interfaces;
using LibraryMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class LoansController : Controller
{
    private readonly ILoanService _loanService;
    private readonly IUserService _userService;
    private readonly IBookService _bookService;

    public LoansController(ILoanService loanService, IUserService userService, IBookService bookService)
    {
        _loanService = loanService;
        _userService = userService;
        _bookService = bookService;
    }

   
    public async Task<IActionResult> Index()
    {
        var response = await _loanService.GetAllAsync();
        return View(response.Data);
    }

   
    public async Task<IActionResult> Create()
    {
        ViewBag.Users = (await _userService.GetAllAsync()).Data;
        ViewBag.Books = (await _bookService.GetAllAsync()).Data;
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(Loan loan)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Users = (await _userService.GetAllAsync()).Data;
            ViewBag.Books = (await _bookService.GetAllAsync()).Data;
            return View(loan);
        }

        await _loanService.CreateAsync(loan);
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _loanService.GetByIdAsync(id);
        if (!response.Success)
            return NotFound();

        ViewBag.Users = (await _userService.GetAllAsync()).Data;
        ViewBag.Books = (await _bookService.GetAllAsync()).Data;
        return View(response.Data);
    }

   
    [HttpPost]
    public async Task<IActionResult> Edit(Loan loan)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Users = (await _userService.GetAllAsync()).Data;
            ViewBag.Books = (await _bookService.GetAllAsync()).Data;
            return View(loan);
        }

        await _loanService.UpdateAsync(loan);
        return RedirectToAction(nameof(Index));
    }

   
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _loanService.GetByIdAsync(id);
        if (!response.Success)
            return NotFound();

        return View(response.Data);
    }

 
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _loanService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
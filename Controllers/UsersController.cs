
using LibraryMVC.Interfaces;
using LibraryMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class UsersController : Controller
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    
    public async Task<IActionResult> Index()
    {
        var response = await _userService.GetAllAsync();
        return View(response.Data);
    }

    
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Create(User user)
    {
        if (!ModelState.IsValid)
            return View(user);

        await _userService.CreateAsync(user);
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _userService.GetByIdAsync(id);
        if (!response.Success)
            return NotFound();

        return View(response.Data);
    }

    
    [HttpPost]
    public async Task<IActionResult> Edit(User user)
    {
        if (!ModelState.IsValid)
            return View(user);

        await _userService.UpdateAsync(user);
        return RedirectToAction(nameof(Index));
    }

    
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _userService.GetByIdAsync(id);
        if (!response.Success)
            return NotFound();

        return View(response.Data);
    }

    // POST: /Users/Delete/5
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _userService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
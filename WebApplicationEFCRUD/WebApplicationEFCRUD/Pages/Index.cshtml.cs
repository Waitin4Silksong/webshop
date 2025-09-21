using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplicationEFCRUD.Models;

namespace WebApplicationEFCRUD.Pages;

public class Index : PageModel
{
    private ApplicationContext context;
    public List<User> Users { get; private set; } = new();

    public Index(ApplicationContext db)
    {
        context = db;
    }

    public void OnGet()
    {
        Users = context.Users.AsNoTracking().ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var user = await context.Users.FindAsync(id);
        if (user != null)
        {
            context.Users.Remove(user);
            await context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
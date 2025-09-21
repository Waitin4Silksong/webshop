using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplicationEFCRUD.Models;

namespace WebApplicationEFCRUD.Pages;
[IgnoreAntiforgeryToken]
public class Create : PageModel
{
    private ApplicationContext context;
    [BindProperty] public User Person { get; set; } = new();

    public Create(ApplicationContext db)
    {
        context = db;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        context.Users.Add(Person);
        await context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
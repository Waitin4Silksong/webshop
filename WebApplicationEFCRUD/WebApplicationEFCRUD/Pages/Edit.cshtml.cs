using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplicationEFCRUD.Models;

namespace WebApplicationEFCRUD.Pages;

[IgnoreAntiforgeryToken]
public class Edit : PageModel
{
    private ApplicationContext context;
    [BindProperty]
    public User? Person { get; set; }

    public Edit(ApplicationContext db)
    {
        context = db;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Person = await context.Users.FindAsync(id);
        if (Person == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        context.Users.Update(Person!);
        await context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
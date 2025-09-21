using Microsoft.EntityFrameworkCore;
using WebApplicationEFCRUD.Models;

var builder = WebApplication.CreateBuilder(args);

string connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationContext>(options => options.UseSqlite(connection));
builder.Services.AddRazorPages();

var app = builder.Build();

app.MapRazorPages();

app.Run();
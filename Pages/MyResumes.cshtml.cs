// using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Models;
using aspnetWebApp.Data;
using System.Security.Claims;

namespace aspnetWebApp.Pages;

public class MyResumesModel : PageModel
{
    private readonly ApplicationDBContext _context;
    public MyResumesModel(ApplicationDBContext context)
    {
        _context = context;
    }

    public List<Student> Students {get; set;} = new();
    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Students = await _context.Students
            .AsNoTracking().Where(student => student.UserId == userId)
            .OrderByDescending(student => student.Id)
            .ToListAsync();
    }
}
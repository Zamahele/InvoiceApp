using InvoiceApp.Core.Entities;
using InvoiceApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Web.Pages.Rent;

public class VacanciesModel : PageModel
{
    private readonly AppDbContext _db;

    public VacanciesModel(AppDbContext db) => _db = db;

    public List<Room> Rooms { get; private set; } = new();
    public int VacantCount => Rooms.Count(r => r.IsActive && string.IsNullOrWhiteSpace(r.TenantName));
    public int OccupiedCount => Rooms.Count(r => r.IsActive && !string.IsNullOrWhiteSpace(r.TenantName));
    public int PausedCount => Rooms.Count(r => !r.IsActive);

    public async Task OnGetAsync()
    {
        Rooms = await _db.Rooms
            .Include(r => r.Property)
            .OrderBy(r => r.IsActive ? 0 : 1)
            .ThenBy(r => !string.IsNullOrWhiteSpace(r.TenantName) ? 1 : 0)
            .ThenBy(r => r.Name)
            .ToListAsync();
    }
}

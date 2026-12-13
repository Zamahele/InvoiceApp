using InvoiceApp.Core.Entities;
using InvoiceApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Web.Pages.Rent;

public class TenantHistoryModel : PageModel
{
    private readonly AppDbContext _db;

    public TenantHistoryModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public int RoomId { get; set; }

    public List<Room> Rooms { get; set; } = new();
    public Room? SelectedRoom { get; set; }
    public List<RentPayment> Payments { get; set; } = new();
    public decimal TotalDue => Payments.Sum(p => p.AmountDue);
    public decimal TotalPaid => Payments.Sum(p => p.AmountPaid ?? 0);
    public decimal Outstanding => Payments.Where(p => !p.IsPaid).Sum(p => p.AmountDue);

    public async Task OnGetAsync()
    {
        Rooms = await _db.Rooms
            .OrderByDescending(r => r.IsActive)
            .ThenBy(r => r.Name)
            .ToListAsync();

        if (RoomId <= 0)
            RoomId = Rooms.FirstOrDefault(r => r.IsActive)?.Id ?? Rooms.FirstOrDefault()?.Id ?? 0;

        if (RoomId == 0)
            return;

        SelectedRoom = Rooms.FirstOrDefault(r => r.Id == RoomId);
        if (SelectedRoom == null)
        {
            RoomId = 0;
            return;
        }

        Payments = await _db.RentPayments
            .Where(p => p.RoomId == RoomId)
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .ToListAsync();
    }
}

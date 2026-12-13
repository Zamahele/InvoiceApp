using InvoiceApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Web.Pages.Rent;

public class ArrearsModel : PageModel
{
    private readonly AppDbContext _db;

    public ArrearsModel(AppDbContext db) => _db = db;

    public List<ArrearsEntry> Entries { get; private set; } = new();
    public decimal TotalOutstanding => Entries.Sum(e => e.Balance);
    public int RoomCount => Entries.Select(e => e.RoomId).Distinct().Count();
    public int MonthCount => Entries.Count;

    public async Task OnGetAsync()
    {
        Entries = await _db.RentPayments
            .Where(p => p.Room.IsActive
                && !string.IsNullOrWhiteSpace(p.Room.TenantName)
                && (!p.IsPaid || (p.AmountPaid ?? 0) < p.AmountDue))
            .OrderBy(p => p.Room.Name)
            .ThenByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .Select(p => new ArrearsEntry
            {
                PaymentId = p.Id,
                RoomId = p.RoomId,
                RoomName = p.Room.Name,
                TenantName = p.Room.TenantName,
                TenantPhone = p.Room.TenantPhone,
                Month = p.Month,
                Year = p.Year,
                AmountDue = p.AmountDue,
                AmountPaid = p.AmountPaid,
                Notes = p.Notes
            })
            .ToListAsync();
    }

    public sealed class ArrearsEntry
    {
        public int PaymentId { get; init; }
        public int RoomId { get; init; }
        public string RoomName { get; init; } = string.Empty;
        public string TenantName { get; init; } = string.Empty;
        public string TenantPhone { get; init; } = string.Empty;
        public int Month { get; init; }
        public int Year { get; init; }
        public decimal AmountDue { get; init; }
        public decimal? AmountPaid { get; init; }
        public string? Notes { get; init; }
        public decimal Balance => Math.Max(AmountDue - (AmountPaid ?? 0), 0);
    }
}

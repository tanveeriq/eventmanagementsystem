using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace EventManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Organizer")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Event summary: total events, total tickets, total registrations, total payments
            var model = new DashboardViewModel
            {
                TotalEvents = await _context.Events.CountAsync(),
                TotalTickets = await _context.Tickets.CountAsync(),
                TotalRegistrations = await _context.EventAttendeeRegistrations.CountAsync(),
                TotalPayments = await _context.Payments.CountAsync(),
                TotalRevenue = await _context.Payments.Where(p => p.Status == "Success").SumAsync(p => (decimal?)p.Amount) ?? 0
            };
            return View(model);
        }

        public async Task<IActionResult> EventReport()
        {
            var events = await _context.Events
                .Include(e => e.Tickets)
                .Include(e => e.Tickets.Select(t => t.Event))
                .ToListAsync();
            return View(events);
        }

        public async Task<IActionResult> TicketSalesReport()
        {
            var sales = await _context.EventAttendeeRegistrations
                .Include(r => r.Event)
                .Include(r => r.Ticket)
                .ToListAsync();
            return View(sales);
        }

        public async Task<IActionResult> PaymentsReport()
        {
            var payments = await _context.Payments
                .Include(p => p.EventAttendeeRegistration)
                .ThenInclude(r => r.Event)
                .ToListAsync();
            return View(payments);
        }
    }

    public class DashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalTickets { get; set; }
        public int TotalRegistrations { get; set; }
        public int TotalPayments { get; set; }
        public decimal TotalRevenue { get; set; }
    }
} 
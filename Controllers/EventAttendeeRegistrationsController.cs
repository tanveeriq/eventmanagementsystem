using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;

namespace EventManagementSystem.Controllers
{
    public class EventAttendeeRegistrationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EventAttendeeRegistrationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: EventAttendeeRegistrations
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["AmountSortParm"] = sortOrder == "Amount" ? "amount_desc" : "Amount";
            ViewData["StatusSortParm"] = sortOrder == "Status" ? "status_desc" : "Status";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var registrations = _context.EventAttendeeRegistrations
                .Include(e => e.Event)
                .Include(e => e.Ticket)
                .Include(e => e.User)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                registrations = registrations.Where(s => 
                    s.User.Email.Contains(searchString) ||
                    s.Event.Title.Contains(searchString) ||
                    s.Ticket.TicketType.Contains(searchString) ||
                    s.PaymentStatus.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    registrations = registrations.OrderByDescending(s => s.User.Email);
                    break;
                case "Date":
                    registrations = registrations.OrderBy(s => s.RegistrationDate);
                    break;
                case "date_desc":
                    registrations = registrations.OrderByDescending(s => s.RegistrationDate);
                    break;
                case "Amount":
                    registrations = registrations.OrderBy(s => s.TotalAmount);
                    break;
                case "amount_desc":
                    registrations = registrations.OrderByDescending(s => s.TotalAmount);
                    break;
                case "Status":
                    registrations = registrations.OrderBy(s => s.PaymentStatus);
                    break;
                case "status_desc":
                    registrations = registrations.OrderByDescending(s => s.PaymentStatus);
                    break;
                default:
                    registrations = registrations.OrderByDescending(s => s.RegistrationDate);
                    break;
            }

            int pageSize = 10;
            return View(await PaginatedList<EventAttendeeRegistration>.CreateAsync(registrations, pageNumber ?? 1, pageSize));
        }

        // GET: EventAttendeeRegistrations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventAttendeeRegistration = await _context.EventAttendeeRegistrations
                .Include(e => e.Event)
                .Include(e => e.Ticket)
                .Include(e => e.User)
                .FirstOrDefaultAsync(m => m.RegistrationId == id);
            if (eventAttendeeRegistration == null)
            {
                return NotFound();
            }

            return View(eventAttendeeRegistration);
        }

        // GET: EventAttendeeRegistrations/Create
        public IActionResult Create(int? eventId, int? ticketId)
        {
            if (eventId.HasValue)
                ViewData["EventId"] = new SelectList(_context.Events.Where(e => e.EventId == eventId), "EventId", "Title", eventId);
            else
                ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title");
            if (ticketId.HasValue)
                ViewData["TicketId"] = new SelectList(_context.Tickets.Where(t => t.TicketId == ticketId), "TicketId", "TicketType", ticketId);
            else
                ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "TicketType");
            // Fetch event and ticket for summary
            if (eventId.HasValue)
            {
                var ev = _context.Events.FirstOrDefault(e => e.EventId == eventId.Value);
                ViewBag.Event = ev;
                ViewBag.EventId = eventId.Value; // Set ViewBag.EventId for the form
            }
            if (ticketId.HasValue)
            {
                var ticket = _context.Tickets.FirstOrDefault(t => t.TicketId == ticketId.Value);
                ViewBag.Ticket = ticket;
                ViewBag.TicketId = ticketId.Value; // Set ViewBag.TicketId for the form
            }
            // UserId will be set in POST
            return View();
        }

        // POST: EventAttendeeRegistrations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RegistrationId,EventId,TicketId,Quantity,TotalAmount,RegistrationDate,PaymentStatus")] EventAttendeeRegistration eventAttendeeRegistration)
        {
            User user = null;
            if (!User.Identity.IsAuthenticated)
            {
                // Get user registration fields from form
                var fullName = Request.Form["FullName"].ToString();
                var email = Request.Form["Email"].ToString();
                var password = Request.Form["Password"].ToString();
                var phone = Request.Form["PhoneNumber"].ToString();
                
                user = new User
                {
                    FullName = fullName,
                    Email = email,
                    PasswordHash = password, // For demo only; hash in production
                    PhoneNumber = phone,
                    Role = "Attendee"
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                // Log in the user
                var claims = new List<System.Security.Claims.Claim>
                {
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Email),
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role)
                };
                var identity = new System.Security.Claims.ClaimsIdentity(claims, "login");
                await HttpContext.SignInAsync(new System.Security.Claims.ClaimsPrincipal(identity));
            }
            else
            {
                // Get the logged-in user
                var email = User.Identity.Name;
                user = _context.Users.FirstOrDefault(u => u.Email == email);
            }

            // Set required fields with proper validation
            if (user != null)
                eventAttendeeRegistration.UserId = user.UserId;

            // Get EventId from form or route parameters
            if (eventAttendeeRegistration.EventId == 0)
            {
                if (int.TryParse(Request.Form["EventId"], out var eid))
                    eventAttendeeRegistration.EventId = eid;
                else if (int.TryParse(Request.Query["eventId"], out var routeEventId))
                    eventAttendeeRegistration.EventId = routeEventId;
            }

            // Get TicketId from form or route parameters
            if (eventAttendeeRegistration.TicketId == 0)
            {
                if (int.TryParse(Request.Form["TicketId"], out var tid))
                    eventAttendeeRegistration.TicketId = tid;
                else if (int.TryParse(Request.Query["ticketId"], out var routeTicketId))
                    eventAttendeeRegistration.TicketId = routeTicketId;
            }

            // Debug logging
            Console.WriteLine($"Debug: EventId = {eventAttendeeRegistration.EventId}, TicketId = {eventAttendeeRegistration.TicketId}, UserId = {eventAttendeeRegistration.UserId}");

            // Validate that Event and Ticket exist
            var eventExists = await _context.Events.AnyAsync(e => e.EventId == eventAttendeeRegistration.EventId);
            var ticketExists = await _context.Tickets.AnyAsync(t => t.TicketId == eventAttendeeRegistration.TicketId);

            Console.WriteLine($"Debug: Event exists = {eventExists}, Ticket exists = {ticketExists}");

            if (!eventExists)
            {
                ModelState.AddModelError("EventId", "Selected event does not exist.");
            }

            if (!ticketExists)
            {
                ModelState.AddModelError("TicketId", "Selected ticket does not exist.");
            }

            if (string.IsNullOrEmpty(eventAttendeeRegistration.PaymentStatus))
                eventAttendeeRegistration.PaymentStatus = "Pending";
            if (eventAttendeeRegistration.RegistrationDate == default)
                eventAttendeeRegistration.RegistrationDate = DateTime.Now;

            // Calculate TotalAmount if not provided
            if (eventAttendeeRegistration.TotalAmount == 0 && ticketExists)
            {
                var ticket = await _context.Tickets.FindAsync(eventAttendeeRegistration.TicketId);
                if (ticket != null)
                {
                    eventAttendeeRegistration.TotalAmount = ticket.Price * eventAttendeeRegistration.Quantity;
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(eventAttendeeRegistration);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = eventAttendeeRegistration.RegistrationId });
            }

            // If we get here, there was an error, so reload the view data
            if (eventAttendeeRegistration.EventId > 0)
            {
                var eventData = await _context.Events.FindAsync(eventAttendeeRegistration.EventId);
                ViewBag.Event = eventData;
                ViewBag.EventId = eventAttendeeRegistration.EventId;
            }

            if (eventAttendeeRegistration.TicketId > 0)
            {
                var ticketData = await _context.Tickets.FindAsync(eventAttendeeRegistration.TicketId);
                ViewBag.Ticket = ticketData;
                ViewBag.TicketId = eventAttendeeRegistration.TicketId;
                ViewBag.TicketPrice = ticketData?.Price ?? 0;
            }

            return View(eventAttendeeRegistration);
        }

        // POST: EventAttendeeRegistrations/CheckEmailAvailability


        // GET: EventAttendeeRegistrations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventAttendeeRegistration = await _context.EventAttendeeRegistrations.FindAsync(id);
            if (eventAttendeeRegistration == null)
            {
                return NotFound();
            }
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Category", eventAttendeeRegistration.EventId);
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "TicketType", eventAttendeeRegistration.TicketId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", eventAttendeeRegistration.UserId);
            return View(eventAttendeeRegistration);
        }

        // POST: EventAttendeeRegistrations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RegistrationId,UserId,EventId,TicketId,Quantity,TotalAmount,RegistrationDate,PaymentStatus")] EventAttendeeRegistration eventAttendeeRegistration)
        {
            if (id != eventAttendeeRegistration.RegistrationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventAttendeeRegistration);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventAttendeeRegistrationExists(eventAttendeeRegistration.RegistrationId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Category", eventAttendeeRegistration.EventId);
            ViewData["TicketId"] = new SelectList(_context.Tickets, "TicketId", "TicketType", eventAttendeeRegistration.TicketId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", eventAttendeeRegistration.UserId);
            return View(eventAttendeeRegistration);
        }

        // GET: EventAttendeeRegistrations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventAttendeeRegistration = await _context.EventAttendeeRegistrations
                .Include(e => e.Event)
                .Include(e => e.Ticket)
                .Include(e => e.User)
                .FirstOrDefaultAsync(m => m.RegistrationId == id);
            if (eventAttendeeRegistration == null)
            {
                return NotFound();
            }

            return View(eventAttendeeRegistration);
        }

        // POST: EventAttendeeRegistrations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventAttendeeRegistration = await _context.EventAttendeeRegistrations.FindAsync(id);
            if (eventAttendeeRegistration != null)
            {
                _context.EventAttendeeRegistrations.Remove(eventAttendeeRegistration);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EventAttendeeRegistrationExists(int id)
        {
            return _context.EventAttendeeRegistrations.Any(e => e.RegistrationId == id);
        }
    }
}

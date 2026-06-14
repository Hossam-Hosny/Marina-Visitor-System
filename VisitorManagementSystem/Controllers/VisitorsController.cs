using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisitorManagementSystem.Models;
using VisitorManagementSystem.Models.Contexts;
using Microsoft.AspNetCore.SignalR;
using VisitorManagementSystem.Hubs;

namespace VisitorManagementSystem.Controllers
{
    public class VisitorsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public VisitorsController(AppDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // GET: Visitors
        public async Task<IActionResult> Index()
        {
            var visitors = await _context.Visitors
        .Where(v => v.Status != VisitorStatus.Completed)
        .OrderBy(v => v.Status)
        .ThenBy(v => v.ArrivalTime)
        .ToListAsync();

            return View(visitors);
        }

        // GET: Visitors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitor = await _context.Visitors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (visitor == null)
            {
                return NotFound();
            }

            return View(visitor);
        }

        // GET: Visitors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Visitors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Purpose,ArrivalTime,Status")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                visitor.ArrivalTime = DateTime.Now; // Set the arrival time to the current time
                visitor.Status = VisitorStatus.Waiting; // Set the initial status to "Waiting"

                _context.Add(visitor);
                await _context.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"New visitor: {visitor.Name} has arrived.");
                return RedirectToAction("Index");
            }
            return View(visitor);
        }

        // GET: Visitors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitor = await _context.Visitors.FindAsync(id);
            if (visitor == null)
            {
                return NotFound();
            }
            return View(visitor);
        }

        // POST: Visitors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Purpose,ArrivalTime,Status")] Visitor visitor)
        {
            if (id != visitor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    visitor.ArrivalTime = DateTime.Now; // Set the arrival time to the current time
                    visitor.Status = VisitorStatus.Waiting; // Set the initial status to "Waiting"

                    _context.Update(visitor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VisitorExists(visitor.Id))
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
            return View(visitor);
        }

        // GET: Visitors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visitor = await _context.Visitors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (visitor == null)
            {
                return NotFound();
            }

            return View(visitor);
        }

        // POST: Visitors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var visitor = await _context.Visitors.FindAsync(id);
            if (visitor != null)
            {
                _context.Visitors.Remove(visitor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VisitorExists(int id)
        {
            return _context.Visitors.Any(e => e.Id == id);
        }

        public async Task<IActionResult> ManagerDashboard()
        {
            var visitors = await _context.Visitors
                .Where(v => v.Status != VisitorStatus.Completed)
                .OrderBy(v => v.ArrivalTime)
                .ToListAsync();

            return View(visitors);
        }


        [HttpPost]
        public async Task<IActionResult> CallVisitor(int id)
        {
            var visitor = await _context.Visitors.FindAsync(id);

            if (visitor == null)
                return NotFound();

            visitor.Status = VisitorStatus.Called;
            visitor.CallTime = DateTime.Now;

            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Visitor {visitor.Name} has been called.");

            return RedirectToAction(nameof(ManagerDashboard));
        }

        [HttpPost]
        public async Task<IActionResult> CompleteVisitor(int id)
        {
            var visitor = await _context.Visitors.FindAsync(id);

            if (visitor == null)
                return NotFound();

            visitor.Status = VisitorStatus.Completed;

            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Visitor {visitor.Name} has completed his visit.");

            return RedirectToAction(nameof(ManagerDashboard));
        }

        [HttpGet]
        public async Task<IActionResult> Report()
        {
            var visitors = await _context.Visitors.ToListAsync();

            return View(visitors);
        }
    }
}

using ContactManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly ContactContext _context;

        public HomeController(ContactContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var contacts = await _context.Contacts
                .Include(contact => contact.Category)
                .OrderBy(contact => contact.LastName)
                .ThenBy(contact => contact.FirstName)
                .ToListAsync();

            return View(contacts);
        }
    }
}

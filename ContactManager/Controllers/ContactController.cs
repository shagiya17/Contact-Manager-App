using ContactManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Controllers
{
    public class ContactController : Controller
    {
        private readonly ContactContext _context;

        public ContactController(ContactContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, string? slug)
        {
            var contact = await _context.Contacts
                .Include(contact => contact.Category)
                .FirstOrDefaultAsync(contact => contact.ContactId == id);

            return contact == null ? NotFound() : View(contact);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            await LoadCategoriesAsync();
            ViewData["FormAction"] = "Add";
            return View("Form", new Contact());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            [Bind("FirstName,LastName,PhoneNumber,Email,CategoryId")] Contact contact)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                ViewData["FormAction"] = "Add";
                return View("Form", contact);
            }

            contact.DateAdded = DateTime.Now;
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{contact.FirstName} {contact.LastName} was added successfully.";
            return RedirectToAction(nameof(Details), new { id = contact.ContactId, slug = contact.Slug });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, string? slug)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();
            ViewData["FormAction"] = "Edit";
            return View("Form", contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("FirstName,LastName,PhoneNumber,Email,CategoryId")] Contact updatedContact)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                updatedContact.ContactId = contact.ContactId;
                await LoadCategoriesAsync();
                ViewData["FormAction"] = "Edit";
                return View("Form", updatedContact);
            }

            contact.FirstName = updatedContact.FirstName;
            contact.LastName = updatedContact.LastName;
            contact.PhoneNumber = updatedContact.PhoneNumber;
            contact.Email = updatedContact.Email;
            contact.CategoryId = updatedContact.CategoryId;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{contact.FirstName} {contact.LastName} was updated successfully.";
            return RedirectToAction(nameof(Details), new { id = contact.ContactId, slug = contact.Slug });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, string? slug)
        {
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(contact => contact.ContactId == id);

            return contact == null ? NotFound() : View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{contact.FirstName} {contact.LastName} was deleted successfully.";
            return RedirectToAction("Index", "Home");
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _context.Categories.OrderBy(category => category.Name).ToListAsync();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");
        }
    }
}

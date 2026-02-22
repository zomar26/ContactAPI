using Microsoft.AspNetCore.Http;
using ContactBookApi.Data;
using ContactBookApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactBookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ContactsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> AddContact([FromBody] Contact contact)
        {
            contact.CreatedAt = DateTime.Now;
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
            return Ok(contact);
        }

        [HttpGet]
        public async Task<IActionResult> GetContacts([FromQuery] string? search)
        {
            var query = _context.Contacts.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.FirstName.Contains(search) || c.LastName.Contains(search) || c.PhoneNumber.Contains(search));
            }
            var contacts = await query.ToListAsync();
            return Ok(contacts);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id , [FromBody] Contact updatedContact)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound(new {message = "unavailable contact"});
            }
            contact.FirstName = updatedContact.FirstName;
            contact.LastName = updatedContact.LastName;
            contact.Email = updatedContact.Email;
            contact.PhoneNumber = updatedContact.PhoneNumber;
            contact.Address = updatedContact.Address;

            await _context.SaveChangesAsync();
            return Ok(contact);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound(new { message = "unavailable contact" });
            }
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
            return Ok(new { message = "contact deleted successfully" });
        }
    }
}

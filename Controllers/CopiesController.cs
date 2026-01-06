using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;

namespace LibraryApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CopiesController(LibraryContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Copy>>> GetCopies()
        {
            return await context.Copies.ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Copy>> GetCopy(int id)
        {
            var copy = await context.Copies.FindAsync(id);
            return copy != null ? copy :  NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<Copy>> PostCopy(Copy copy)
        {
            var book = await context.Books.FindAsync(copy.BookId);
            if (book == null)
            {
                return BadRequest("Invalid BookId. No such book exists..");
            }

            context.Copies.Add(copy);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetCopy", new { id = copy.Id }, copy);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutCopy(int id, Copy copy)
        {
            if (id != copy.Id)
            {
                return BadRequest();
            }

            context.Entry(copy).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.Copies.Any(e => e.Id == id))
                {
                    return NotFound();
                }
            }
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await context.Copies.FindAsync(id);
            if (copy == null)
            {
                return NotFound();
            }

            context.Copies.Remove(copy);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthorsController(LibraryContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
        {
            return await context.Authors.ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Author>> GetAuthor(int id)
        {
            var author = await context.Authors.FindAsync(id);
            return author != null ? author : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<Author>> PostAuthor(AuthorCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                return BadRequest();

            var author = new Author { FirstName = dto.FirstName, LastName = dto.LastName };
            context.Authors.Add(author);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, author);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAuthor(int id, Author author)
        {
            if (id != author.Id || string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName)) return BadRequest();

            context.Entry(author).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!context.Authors.Any(e => e.Id == id)) return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await context.Authors.FindAsync(id);
            if (author == null) return NotFound();

            context.Authors.Remove(author);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
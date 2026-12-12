using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("copies")]
public class CopiesController(LibraryDb db) : ControllerBase
{
    [HttpGet]
    public async Task<List<CopyDto>> List()
    {
        return await db.Copies
            .OrderBy(c => c.Id)
            .Select(c => new CopyDto(c.Id, c.BookId))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CopyDto>> Get(int id)
    {
        var copy = await db.Copies.FindAsync(id);

        if (copy == null)
            return NotFound();

        return Ok(new CopyDto(copy.Id, copy.BookId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CopyInput input)
    {
        if (!await db.Books.AnyAsync(
            b => b.Id == input.BookId))
        {
            return BadRequest("Ksiazka nie istnieje.");
        }

        var copy = new BookCopy
        {
            BookId = input.BookId
        };

        db.Copies.Add(copy);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = copy.Id },
            new CopyDto(copy.Id, copy.BookId));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, CopyInput input)
    {
        var copy = await db.Copies.FindAsync(id);

        if (copy == null)
            return NotFound();

        if (!await db.Books.AnyAsync(
            b => b.Id == input.BookId))
        {
            return BadRequest("Ksiazka nie istnieje.");
        }

        copy.BookId = input.BookId;

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await db.Copies.FindAsync(id);

        if (copy == null)
            return NotFound();

        db.Copies.Remove(copy);
        await db.SaveChangesAsync();

        return NoContent();
    }
}

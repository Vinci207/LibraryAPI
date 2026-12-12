using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("books")]
public class BooksController(LibraryDb db) : ControllerBase
{
    private IQueryable<BookDto> Query(
        int? id = null, int? authorId = null) =>
        db.Books
            .Where(b => authorId == null ||
                        b.AuthorId == authorId)
            .Where(b => id == null || b.Id == id)
            .OrderBy(b => b.Id)
            .Select(b => new BookDto(
                b.Id,
                b.Title,
                b.Year,
                new AuthorDto(
                    b.Author.Id,
                    b.Author.FirstName,
                    b.Author.LastName)));

    [HttpGet]
    public Task<List<BookDto>> List([FromQuery] int? authorId)
    {
        return Query(authorId: authorId).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> Get(int id)
    {
        var book = await Query(id).SingleOrDefaultAsync();

        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookInput input)
    {
        if (!await db.Authors.AnyAsync(
            a => a.Id == input.AuthorId))
        {
            return BadRequest("Autor nie istnieje.");
        }

        var book = new Book
        {
            Title = input.Title,
            Year = input.Year,
            AuthorId = input.AuthorId
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();

        var result = await Query(book.Id).SingleAsync();

        return CreatedAtAction(
            nameof(Get), new { id = book.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, BookInput input)
    {
        var book = await db.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        if (!await db.Authors.AnyAsync(
            a => a.Id == input.AuthorId))
        {
            return BadRequest("Autor nie istnieje.");
        }

        book.Title = input.Title;
        book.Year = input.Year;
        book.AuthorId = input.AuthorId;

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await db.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        db.Books.Remove(book);
        await db.SaveChangesAsync();

        return NoContent();
    }
}

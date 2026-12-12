using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("authors")]
public class AuthorsController(LibraryDb db) : ControllerBase
{
    private IQueryable<AuthorDto> Query(int? id = null) =>
        db.Authors
            .Where(a => id == null || a.Id == id)
            .OrderBy(a => a.Id)
            .Select(a => new AuthorDto(
                a.Id, a.FirstName, a.LastName));

    [HttpGet]
    public Task<List<AuthorDto>> List()
    {
        return Query().ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> Get(int id)
    {
        var author = await Query(id).SingleOrDefaultAsync();

        if (author == null)
            return NotFound();

        return Ok(author);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AuthorInput input)
    {
        var author = new Author
        {
            FirstName = input.FirstName,
            LastName = input.LastName
        };

        db.Authors.Add(author);
        await db.SaveChangesAsync();

        var result = await Query(author.Id).SingleAsync();

        return CreatedAtAction(
            nameof(Get), new { id = author.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, AuthorInput input)
    {
        var author = await db.Authors.FindAsync(id);

        if (author == null)
            return NotFound();

        author.FirstName = input.FirstName;
        author.LastName = input.LastName;

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await db.Authors.FindAsync(id);

        if (author == null)
            return NotFound();

        db.Authors.Remove(author);
        await db.SaveChangesAsync();

        return NoContent();
    }
}

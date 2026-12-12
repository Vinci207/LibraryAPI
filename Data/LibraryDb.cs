using Microsoft.EntityFrameworkCore;

public class LibraryDb : DbContext
{
    public LibraryDb(DbContextOptions<LibraryDb> options)
        : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> Copies => Set<BookCopy>();
}

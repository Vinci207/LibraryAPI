using System.ComponentModel.DataAnnotations;

public record BookInput(
    [Required] string Title,
    [Range(0, int.MaxValue)] int Year,
    int AuthorId
);

public record BookDto(
    int Id,
    string Title,
    int Year,
    AuthorDto Author
);

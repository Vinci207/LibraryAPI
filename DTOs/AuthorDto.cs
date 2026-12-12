using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public record AuthorInput(
    [Required]
    [property: JsonPropertyName("first_name")]
    string FirstName,

    [Required]
    [property: JsonPropertyName("last_name")]
    string LastName
);

public record AuthorDto(
    int Id,

    [property: JsonPropertyName("first_name")]
    string FirstName,

    [property: JsonPropertyName("last_name")]
    string LastName
);

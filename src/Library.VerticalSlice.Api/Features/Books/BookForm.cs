using Newtonsoft.Json;

namespace Library.VerticalSlice.Api.Features.Books;

public class BookForm
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("category")]
    public string Category { get; set; } = string.Empty;

    [JsonProperty("libraryId")]
    public int LibraryId { get; set; }
}

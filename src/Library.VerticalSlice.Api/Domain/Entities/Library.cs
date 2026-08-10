using System.Collections.Generic;

namespace Library.VerticalSlice.Api.Domain.Entities
{
    public class Library
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public List<Book> Books { get; set; } = new();
    }
}

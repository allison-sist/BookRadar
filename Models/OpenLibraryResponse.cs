using System.Text.Json.Serialization;

namespace BookRadar.Models
{
    public class OpenLibraryResponse
    {
        [JsonPropertyName("docs")]
        public List<Doc> Docs { get; set; } = new();
    }

    public class Doc
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("publish_year")]
        public List<int>? PublishYear { get; set; }

        [JsonPropertyName("publisher")]
        public List<string>? Publisher { get; set; }

        [JsonPropertyName("publisher_facet")]
        public List<string>? PublisherFacet { get; set; }
    }

    // --- este bloque es BookResult ---
    public class BookResult
    {
        public string Title { get; set; } = string.Empty;
        public int? FirstPublishYear { get; set; }
        public string? Publisher { get; set; }

        public string PublisherOrDash => string.IsNullOrWhiteSpace(Publisher) ? "—" : Publisher!;
    }
}

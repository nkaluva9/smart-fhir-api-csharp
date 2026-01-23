namespace SmartFhir.Core.Models;

public class SearchParameters
{
    public string? ResourceType { get; set; }
    public int Count { get; set; } = 20;
    public int Offset { get; set; } = 0;
    public Dictionary<string, string> Filters { get; set; } = new();
}

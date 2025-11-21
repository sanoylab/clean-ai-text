namespace clean_ai_content.Models;

public class DetectedAnomaly
{
    public int Position { get; set; }
    public char Character { get; set; }
    public string UnicodeCode { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}


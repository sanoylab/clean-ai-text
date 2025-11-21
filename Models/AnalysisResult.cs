namespace clean_ai_content.Models;

public class AnalysisResult
{
    public string OriginalText { get; set; } = string.Empty;
    public string CleanedText { get; set; } = string.Empty;
    public List<DetectedAnomaly> Anomalies { get; set; } = new();
    public Dictionary<string, int> CategoryCounts { get; set; } = new();
    public int TotalAnomalies => Anomalies.Count;
}


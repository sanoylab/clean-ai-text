namespace clean_ai_content.Models;

public class TextAnalysisViewModel
{
    public string? InputText { get; set; }
    public AnalysisResult? Result { get; set; }
    public bool HasResult => Result != null;
}


using clean_ai_content.Models;

namespace clean_ai_content.Services;

public interface ITextAnalysisService
{
    AnalysisResult AnalyzeText(string text);
}


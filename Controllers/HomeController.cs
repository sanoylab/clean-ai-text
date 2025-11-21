using Microsoft.AspNetCore.Mvc;
using clean_ai_content.Models;
using clean_ai_content.Services;

namespace clean_ai_content.Controllers;

public class HomeController : Controller
{
    private readonly ITextAnalysisService _analysisService;
    private readonly ITextCleanerService _cleanerService;

    public HomeController(ITextAnalysisService analysisService, ITextCleanerService cleanerService)
    {
        _analysisService = analysisService;
        _cleanerService = cleanerService;
    }

    public IActionResult Index()
    {
        return View(new TextAnalysisViewModel());
    }

    [HttpPost]
    public IActionResult Analyze(string inputText)
    {
        if (string.IsNullOrWhiteSpace(inputText))
        {
            return View("Index", new TextAnalysisViewModel { InputText = inputText });
        }

        var result = _analysisService.AnalyzeText(inputText);
        result.CleanedText = _cleanerService.CleanText(inputText);

        var viewModel = new TextAnalysisViewModel
        {
            InputText = inputText,
            Result = result
        };

        return View("Index", viewModel);
    }
}


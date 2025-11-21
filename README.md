# AI Text Cleaner

A modern web application built with .NET 10 ASP.NET Core MVC that detects and removes hidden characters, watermarks, and anomalies from AI-generated text.

## Features

- **Comprehensive Detection**: Identifies zero-width characters, unusual whitespace, homoglyphs, control characters, and invisible marks
- **Visual Highlighting**: Color-coded display of detected anomalies with tooltips showing detailed information
- **Text Cleaning**: Automatically removes detected anomalies while preserving intentional formatting
- **Modern UI**: Clean, responsive design built with Bootstrap 5
- **Easy to Use**: Simple paste-and-analyze workflow

## Detected Anomaly Types

- **Zero-Width Characters**: Zero Width Space (U+200B), Zero Width Non-Joiner (U+200C), Zero Width Joiner (U+200D), BOM (U+FEFF)
- **Unusual Whitespace**: Non-breaking spaces, em/en spaces, thin spaces, figure spaces, hair spaces
- **Homoglyphs**: Characters that visually mimic ASCII (e.g., Cyrillic 'а' vs Latin 'a')
- **Control Characters**: Line/paragraph separators, direction marks (LTR/RTL)
- **Invisible Marks**: Soft hyphens, combining diacritical marks

## Prerequisites

- Docker and Docker Compose installed
- .NET 10 SDK (for local development without Docker)

## Running with Docker

1. Build and run the application:
```bash
docker-compose up --build
```

2. Open your browser and navigate to:
```
http://localhost:8080
```

## Running Locally (without Docker)

1. Restore dependencies:
```bash
dotnet restore
```

2. Run the application:
```bash
dotnet run
```

3. Open your browser and navigate to:
```
https://localhost:5001
```

## Usage

1. Paste your AI-generated text into the input textarea
2. Click "Analyze Text" to detect anomalies
3. Review the highlighted anomalies in the analysis section
4. Copy or download the cleaned text from the output section

## Project Structure

```
clean-ai-content/
├── Controllers/
│   └── HomeController.cs          # MVC controller handling requests
├── Models/
│   ├── AnalysisResult.cs          # Analysis result DTO
│   ├── DetectedAnomaly.cs         # Individual anomaly model
│   └── TextAnalysisViewModel.cs   # View model
├── Services/
│   ├── ITextAnalysisService.cs    # Analysis service interface
│   ├── TextAnalysisService.cs     # Text analysis implementation
│   ├── ITextCleanerService.cs     # Cleaner service interface
│   └── TextCleanerService.cs      # Text cleaning implementation
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Main UI page
│   └── Shared/
│       └── _Layout.cshtml         # Layout template
├── wwwroot/
│   ├── css/
│   │   └── site.css              # Custom styles
│   └── js/
│       └── site.js               # Interactive features
├── Dockerfile                     # Docker configuration
├── docker-compose.yml             # Docker Compose configuration
└── Program.cs                     # Application entry point
```

## Technology Stack

- .NET 9 (ASP.NET Core MVC) - Note: Updated from .NET 10 as it's not yet available
- Bootstrap 5
- Vanilla JavaScript
- Docker

## License

This project is open source and available for personal and commercial use.


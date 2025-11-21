using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace clean_ai_content.Services;

public class TextCleanerService : ITextCleanerService
{
    public string CleanText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        var sb = new StringBuilder(text.Length);
        
        // Homoglyph mapping (Cyrillic to Latin)
        var homoglyphMap = new Dictionary<char, char>
        {
            { '\u0430', 'a' }, { '\u0435', 'e' }, { '\u043E', 'o' }, { '\u0440', 'p' },
            { '\u0441', 'c' }, { '\u0443', 'y' }, { '\u0445', 'x' }, { '\u0432', 'B' },
            { '\u0437', '3' }, { '\u0410', 'A' }, { '\u0412', 'B' }, { '\u0415', 'E' },
            { '\u041A', 'K' }, { '\u041C', 'M' }, { '\u041D', 'H' }, { '\u041E', 'O' },
            { '\u0420', 'P' }, { '\u0421', 'C' }, { '\u0422', 'T' }, { '\u0423', 'Y' },
            { '\u0425', 'X' }
        };

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            int codePoint = c;
            var unicodeCategory = char.GetUnicodeCategory(c);

            // Skip zero-width characters
            if (codePoint == 0x200B || codePoint == 0x200C || codePoint == 0x200D || codePoint == 0xFEFF)
                continue;

            // Skip control characters (except newlines, tabs, carriage returns)
            if (codePoint >= 0x0000 && codePoint <= 0x001F && codePoint != 0x0009 && codePoint != 0x000A && codePoint != 0x000D)
                continue;
            
            if (codePoint == 0x007F) // DEL
                continue;
            
            if (codePoint >= 0x0080 && codePoint <= 0x009F) // C1 control characters
                continue;

            // Skip line/paragraph separators
            if (codePoint == 0x2028 || codePoint == 0x2029)
                continue;

            // Skip direction marks
            if (codePoint == 0x200E || codePoint == 0x200F || 
                codePoint == 0x202A || codePoint == 0x202B || codePoint == 0x202C || 
                codePoint == 0x202D || codePoint == 0x202E)
                continue;

            // Skip soft hyphens and other invisible marks
            if (codePoint == 0x00AD || codePoint == 0x2060 || codePoint == 0x2061 || 
                codePoint == 0x2062 || codePoint == 0x2063 || codePoint == 0x2064)
                continue;

            // Skip combining characters
            if (unicodeCategory == UnicodeCategory.NonSpacingMark ||
                unicodeCategory == UnicodeCategory.SpacingCombiningMark ||
                unicodeCategory == UnicodeCategory.EnclosingMark)
                continue;

            // Skip format characters
            if (unicodeCategory == UnicodeCategory.Format)
                continue;

            // Skip surrogate characters
            if (unicodeCategory == UnicodeCategory.Surrogate)
                continue;

            // Replace homoglyphs
            if (homoglyphMap.ContainsKey(c))
            {
                sb.Append(homoglyphMap[c]);
                continue;
            }

            // Normalize unusual whitespace to regular space
            if (IsUnusualWhitespace(c))
            {
                // Preserve newlines, carriage returns, and tabs
                if (c == '\n' || c == '\r' || c == '\t')
                {
                    sb.Append(c);
                }
                else
                {
                    sb.Append(' ');
                }
                continue;
            }

            // Keep everything else (including standard ASCII)
            sb.Append(c);
        }

        // Normalize multiple spaces to single space (but preserve newlines)
        var cleaned = sb.ToString();
        cleaned = Regex.Replace(cleaned, @"[ \t]+", " ");
        cleaned = Regex.Replace(cleaned, @" +(\r?\n)", "$1");
        cleaned = Regex.Replace(cleaned, @"(\r?\n) +", "$1");

        // Remove markdown and format the output
        cleaned = FormatText(cleaned);

        return cleaned.Trim();
    }

    private string FormatText(string text)
    {
        // Remove markdown formatting first
        text = RemoveMarkdown(text);
        
        // Normalize line endings
        text = text.Replace("\r\n", "\n").Replace("\r", "\n");
        
        // Split into lines for processing
        var lines = text.Split('\n');
        var formattedLines = new List<string>();
        bool inList = false;
        bool previousWasEmpty = false;
        
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            
            // Skip completely empty lines if previous was also empty
            if (string.IsNullOrWhiteSpace(line))
            {
                if (!previousWasEmpty && formattedLines.Count > 0)
                {
                    formattedLines.Add("");
                    previousWasEmpty = true;
                }
                inList = false;
                continue;
            }
            
            previousWasEmpty = false;
            
            // Detect if this looks like a heading (short line, ends with colon or is all caps)
            bool isHeading = false;
            if (line.Length < 100 && (line.EndsWith(':') || IsLikelyHeading(line)))
            {
                isHeading = true;
            }
            
            // Format headings
            if (isHeading && formattedLines.Count > 0)
            {
                formattedLines.Add(""); // Add blank line before heading
                formattedLines.Add(line);
                formattedLines.Add(""); // Add blank line after heading
                inList = false;
                continue;
            }
            
            // Detect numbered lists (1. 2. etc.) or bullet points
            if (Regex.IsMatch(line, @"^\d+[\.\)]\s+") || Regex.IsMatch(line, @"^[-•*]\s+"))
            {
                if (!inList && formattedLines.Count > 0 && !string.IsNullOrWhiteSpace(formattedLines.Last()))
                {
                    formattedLines.Add(""); // Add blank line before list
                }
                formattedLines.Add(line);
                inList = true;
                continue;
            }
            
            // Regular paragraph text
            if (inList)
            {
                formattedLines.Add(""); // End list with blank line
                inList = false;
            }
            
            formattedLines.Add(line);
        }
        
        // Join lines back together
        text = string.Join("\n", formattedLines);
        
        // Clean up excessive blank lines (max 2 consecutive)
        text = Regex.Replace(text, @"\n{3,}", "\n\n");
        
        // Ensure proper spacing around punctuation
        text = Regex.Replace(text, @"([.!?])([A-Z])", "$1 $2");
        
        // Fix spacing around colons
        text = Regex.Replace(text, @"([^:]):([^\s])", "$1: $2");
        
        // Clean up any remaining markdown artifacts
        text = Regex.Replace(text, @"\*+", "");
        text = Regex.Replace(text, @"_+", "");
        text = Regex.Replace(text, @"#+", "");
        
        return text.Trim();
    }
    
    private bool IsLikelyHeading(string line)
    {
        // Check if line is short and contains mostly capital letters or title case
        if (line.Length > 80) return false;
        
        int upperCount = 0;
        int letterCount = 0;
        
        foreach (char c in line)
        {
            if (char.IsLetter(c))
            {
                letterCount++;
                if (char.IsUpper(c))
                    upperCount++;
            }
        }
        
        if (letterCount == 0) return false;
        
        // If more than 50% are uppercase, likely a heading
        return (double)upperCount / letterCount > 0.5;
    }

    private string RemoveMarkdown(string text)
    {
        // Remove markdown headers (# ## ### etc.)
        text = Regex.Replace(text, @"^#{1,6}\s+", "", RegexOptions.Multiline);
        
        // Remove bold/italic markdown (**text** or __text__)
        text = Regex.Replace(text, @"\*\*([^*]+)\*\*", "$1");
        text = Regex.Replace(text, @"__([^_]+)__", "$1");
        
        // Remove single asterisk/underscore italic (*text* or _text_)
        text = Regex.Replace(text, @"(?<!\*)\*([^*]+)\*(?!\*)", "$1");
        text = Regex.Replace(text, @"(?<!_)_([^_]+)_(?!_)", "$1");
        
        // Remove markdown links [text](url)
        text = Regex.Replace(text, @"\[([^\]]+)\]\([^\)]+\)", "$1");
        
        // Remove markdown images ![alt](url)
        text = Regex.Replace(text, @"!\[([^\]]*)\]\([^\)]+\)", "");
        
        // Remove markdown code blocks ```
        text = Regex.Replace(text, @"```[\s\S]*?```", "");
        text = Regex.Replace(text, @"`([^`]+)`", "$1");
        
        // Remove markdown lists (- * +) but preserve the content
        text = Regex.Replace(text, @"^[\s]*[-*+]\s+", "", RegexOptions.Multiline);
        text = Regex.Replace(text, @"^[\s]*\d+\.\s+", "", RegexOptions.Multiline);
        
        // Remove markdown blockquotes (>)
        text = Regex.Replace(text, @"^>\s+", "", RegexOptions.Multiline);
        
        // Remove horizontal rules (--- or ***)
        text = Regex.Replace(text, @"^[-*]{3,}$", "", RegexOptions.Multiline);
        
        return text;
    }

    private bool IsUnusualWhitespace(char c)
    {
        int codePoint = c;
        return codePoint == 0x00A0 || // Non-breaking space
               (codePoint >= 0x2000 && codePoint <= 0x200A) || // Various spaces
               codePoint == 0x202F || // Narrow no-break space
               codePoint == 0x205F || // Medium Mathematical Space
               codePoint == 0x3000; // Ideographic Space
    }
}

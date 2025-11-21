using clean_ai_content.Models;
using System.Text;
using System.Globalization;

namespace clean_ai_content.Services;

public class TextAnalysisService : ITextAnalysisService
{
    public AnalysisResult AnalyzeText(string text)
    {
        var result = new AnalysisResult
        {
            OriginalText = text
        };

        var anomalies = new List<DetectedAnomaly>();
        var categoryCounts = new Dictionary<string, int>();

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            var detectedAnomalies = DetectAnomalies(c, i);
            
            foreach (var anomaly in detectedAnomalies)
            {
                anomalies.Add(anomaly);
                
                if (!categoryCounts.ContainsKey(anomaly.Category))
                {
                    categoryCounts[anomaly.Category] = 0;
                }
                categoryCounts[anomaly.Category]++;
            }
        }

        result.Anomalies = anomalies;
        result.CategoryCounts = categoryCounts;

        return result;
    }

    private List<DetectedAnomaly> DetectAnomalies(char c, int position)
    {
        var anomalies = new List<DetectedAnomaly>();
        int codePoint = c;
        var unicodeCategory = char.GetUnicodeCategory(c);

        // Zero-width characters
        if (codePoint == 0x200B) // Zero Width Space
            anomalies.Add(CreateAnomaly(position, c, "U+200B", "Zero-Width", "Zero Width Space"));
        else if (codePoint == 0x200C) // Zero Width Non-Joiner
            anomalies.Add(CreateAnomaly(position, c, "U+200C", "Zero-Width", "Zero Width Non-Joiner"));
        else if (codePoint == 0x200D) // Zero Width Joiner
            anomalies.Add(CreateAnomaly(position, c, "U+200D", "Zero-Width", "Zero Width Joiner"));
        else if (codePoint == 0xFEFF) // Zero Width No-Break Space (BOM)
            anomalies.Add(CreateAnomaly(position, c, "U+FEFF", "Zero-Width", "Zero Width No-Break Space (BOM)"));

        // Control characters (except common ones: \n=10, \r=13, \t=9)
        if (codePoint >= 0x0000 && codePoint <= 0x001F && codePoint != 0x0009 && codePoint != 0x000A && codePoint != 0x000D)
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Control Character", 
                GetControlCharacterName(codePoint)));
        }
        else if (codePoint == 0x007F) // DEL character
        {
            anomalies.Add(CreateAnomaly(position, c, "U+007F", "Control Character", "Delete (DEL)"));
        }
        else if (codePoint >= 0x0080 && codePoint <= 0x009F) // C1 control characters
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Control Character", 
                $"C1 Control Character (U+{codePoint:X4})"));
        }

        // Unusual whitespace
        if (codePoint == 0x00A0) // Non-breaking space
            anomalies.Add(CreateAnomaly(position, c, "U+00A0", "Unusual Whitespace", "Non-breaking Space"));
        else if (codePoint >= 0x2000 && codePoint <= 0x200A) // Various spaces
        {
            var spaceNames = new Dictionary<int, string>
            {
                { 0x2000, "En Quad" },
                { 0x2001, "Em Quad" },
                { 0x2002, "En Space" },
                { 0x2003, "Em Space" },
                { 0x2004, "Three-Per-Em Space" },
                { 0x2005, "Four-Per-Em Space" },
                { 0x2006, "Six-Per-Em Space" },
                { 0x2007, "Figure Space" },
                { 0x2008, "Punctuation Space" },
                { 0x2009, "Thin Space" },
                { 0x200A, "Hair Space" }
            };
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Unusual Whitespace", 
                spaceNames.GetValueOrDefault(codePoint, $"Unusual Space (U+{codePoint:X4})")));
        }
        else if (codePoint == 0x202F) // Narrow No-Break Space
            anomalies.Add(CreateAnomaly(position, c, "U+202F", "Unusual Whitespace", "Narrow No-Break Space"));
        else if (codePoint == 0x205F) // Medium Mathematical Space
            anomalies.Add(CreateAnomaly(position, c, "U+205F", "Unusual Whitespace", "Medium Mathematical Space"));
        else if (codePoint == 0x3000) // Ideographic Space
            anomalies.Add(CreateAnomaly(position, c, "U+3000", "Unusual Whitespace", "Ideographic Space"));

        // Direction marks
        if (codePoint == 0x200E) // Left-to-Right Mark
            anomalies.Add(CreateAnomaly(position, c, "U+200E", "Control Character", "Left-to-Right Mark"));
        else if (codePoint == 0x200F) // Right-to-Left Mark
            anomalies.Add(CreateAnomaly(position, c, "U+200F", "Control Character", "Right-to-Left Mark"));
        else if (codePoint == 0x202A) // Left-to-Right Embedding
            anomalies.Add(CreateAnomaly(position, c, "U+202A", "Control Character", "Left-to-Right Embedding"));
        else if (codePoint == 0x202B) // Right-to-Left Embedding
            anomalies.Add(CreateAnomaly(position, c, "U+202B", "Control Character", "Right-to-Left Embedding"));
        else if (codePoint == 0x202C) // Pop Directional Formatting
            anomalies.Add(CreateAnomaly(position, c, "U+202C", "Control Character", "Pop Directional Formatting"));
        else if (codePoint == 0x202D) // Left-to-Right Override
            anomalies.Add(CreateAnomaly(position, c, "U+202D", "Control Character", "Left-to-Right Override"));
        else if (codePoint == 0x202E) // Right-to-Left Override
            anomalies.Add(CreateAnomaly(position, c, "U+202E", "Control Character", "Right-to-Left Override"));

        // Line/Paragraph separators
        if (codePoint == 0x2028) // Line Separator
            anomalies.Add(CreateAnomaly(position, c, "U+2028", "Control Character", "Line Separator"));
        else if (codePoint == 0x2029) // Paragraph Separator
            anomalies.Add(CreateAnomaly(position, c, "U+2029", "Control Character", "Paragraph Separator"));

        // Soft hyphen and other invisible marks
        if (codePoint == 0x00AD) // Soft Hyphen
            anomalies.Add(CreateAnomaly(position, c, "U+00AD", "Invisible Mark", "Soft Hyphen"));
        else if (codePoint == 0x2060) // Word Joiner
            anomalies.Add(CreateAnomaly(position, c, "U+2060", "Invisible Mark", "Word Joiner"));
        else if (codePoint == 0x2061) // Function Application
            anomalies.Add(CreateAnomaly(position, c, "U+2061", "Invisible Mark", "Function Application"));
        else if (codePoint == 0x2062) // Invisible Times
            anomalies.Add(CreateAnomaly(position, c, "U+2062", "Invisible Mark", "Invisible Times"));
        else if (codePoint == 0x2063) // Invisible Separator
            anomalies.Add(CreateAnomaly(position, c, "U+2063", "Invisible Mark", "Invisible Separator"));
        else if (codePoint == 0x2064) // Invisible Plus
            anomalies.Add(CreateAnomaly(position, c, "U+2064", "Invisible Mark", "Invisible Plus"));

        // Combining characters (diacritics)
        if (unicodeCategory == UnicodeCategory.NonSpacingMark)
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Combining Character", 
                "Combining Diacritical Mark"));
        }
        else if (unicodeCategory == UnicodeCategory.SpacingCombiningMark)
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Combining Character", 
                "Spacing Combining Mark"));
        }
        else if (unicodeCategory == UnicodeCategory.EnclosingMark)
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Combining Character", 
                "Enclosing Mark"));
        }

        // Homoglyphs (Cyrillic look-alikes)
        var homoglyphs = new Dictionary<char, (string, string)>
        {
            { '\u0430', ("U+0430", "Cyrillic 'а' (looks like Latin 'a')") },
            { '\u0435', ("U+0435", "Cyrillic 'е' (looks like Latin 'e')") },
            { '\u043E', ("U+043E", "Cyrillic 'о' (looks like Latin 'o')") },
            { '\u0440', ("U+0440", "Cyrillic 'р' (looks like Latin 'p')") },
            { '\u0441', ("U+0441", "Cyrillic 'с' (looks like Latin 'c')") },
            { '\u0443', ("U+0443", "Cyrillic 'у' (looks like Latin 'y')") },
            { '\u0445', ("U+0445", "Cyrillic 'х' (looks like Latin 'x')") },
            { '\u044A', ("U+044A", "Cyrillic 'ъ' (hard sign)") },
            { '\u044B', ("U+044B", "Cyrillic 'ы'") },
            { '\u044C', ("U+044C", "Cyrillic 'ь' (soft sign)") },
            { '\u0432', ("U+0432", "Cyrillic 'в' (looks like Latin 'B')") },
            { '\u0437', ("U+0437", "Cyrillic 'з' (looks like Latin '3')") },
            { '\u0438', ("U+0438", "Cyrillic 'и'") },
            { '\u043B', ("U+043B", "Cyrillic 'л'") },
            { '\u043D', ("U+043D", "Cyrillic 'н' (looks like Latin 'H')") },
            { '\u043F', ("U+043F", "Cyrillic 'п' (looks like Latin 'n')") },
            { '\u0442', ("U+0442", "Cyrillic 'т'") },
            { '\u0448', ("U+0448", "Cyrillic 'ш'") },
            { '\u0449', ("U+0449", "Cyrillic 'щ'") },
            { '\u044D', ("U+044D", "Cyrillic 'э'") },
            { '\u044E', ("U+044E", "Cyrillic 'ю'") },
            { '\u044F', ("U+044F", "Cyrillic 'я'") },
            { '\u0410', ("U+0410", "Cyrillic 'А' (looks like Latin 'A')") },
            { '\u0412', ("U+0412", "Cyrillic 'В' (looks like Latin 'B')") },
            { '\u0415', ("U+0415", "Cyrillic 'Е' (looks like Latin 'E')") },
            { '\u041A', ("U+041A", "Cyrillic 'К' (looks like Latin 'K')") },
            { '\u041C', ("U+041C", "Cyrillic 'М' (looks like Latin 'M')") },
            { '\u041D', ("U+041D", "Cyrillic 'Н' (looks like Latin 'H')") },
            { '\u041E', ("U+041E", "Cyrillic 'О' (looks like Latin 'O')") },
            { '\u0420', ("U+0420", "Cyrillic 'Р' (looks like Latin 'P')") },
            { '\u0421', ("U+0421", "Cyrillic 'С' (looks like Latin 'C')") },
            { '\u0422', ("U+0422", "Cyrillic 'Т' (looks like Latin 'T')") },
            { '\u0423', ("U+0423", "Cyrillic 'У' (looks like Latin 'Y')") },
            { '\u0425', ("U+0425", "Cyrillic 'Х' (looks like Latin 'X')") },
        };

        if (homoglyphs.ContainsKey(c))
        {
            var (unicode, desc) = homoglyphs[c];
            anomalies.Add(CreateAnomaly(position, c, unicode, "Homoglyph", desc));
        }

        // Detect characters outside ASCII printable range that might be suspicious
        // This catches Unicode characters that aren't standard ASCII
        if (codePoint > 0x007E && codePoint < 0x00A0 && codePoint != 0x00A0 && codePoint != 0x00AD)
        {
            // C1 control characters already handled above, but catch others
            if (!anomalies.Any(a => a.Position == position))
            {
                anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Non-ASCII Character", 
                    $"Non-ASCII character (U+{codePoint:X4})"));
            }
        }

        // Detect other suspicious Unicode categories
        if (unicodeCategory == UnicodeCategory.Format)
        {
            if (!anomalies.Any(a => a.Position == position))
            {
                anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Format Character", 
                    $"Format character (U+{codePoint:X4})"));
            }
        }
        else if (unicodeCategory == UnicodeCategory.PrivateUse)
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Private Use Character", 
                $"Private Use character (U+{codePoint:X4})"));
        }
        else if (unicodeCategory == UnicodeCategory.Surrogate)
        {
            anomalies.Add(CreateAnomaly(position, c, $"U+{codePoint:X4}", "Surrogate Character", 
                $"Surrogate character (U+{codePoint:X4})"));
        }

        return anomalies;
    }

    private DetectedAnomaly CreateAnomaly(int position, char character, string unicodeCode, string category, string description)
    {
        return new DetectedAnomaly
        {
            Position = position,
            Character = character,
            UnicodeCode = unicodeCode,
            Category = category,
            Description = description
        };
    }

    private string GetControlCharacterName(int codePoint)
    {
        return codePoint switch
        {
            0x0000 => "Null (NUL)",
            0x0001 => "Start of Heading (SOH)",
            0x0002 => "Start of Text (STX)",
            0x0003 => "End of Text (ETX)",
            0x0004 => "End of Transmission (EOT)",
            0x0005 => "Enquiry (ENQ)",
            0x0006 => "Acknowledge (ACK)",
            0x0007 => "Bell (BEL)",
            0x0008 => "Backspace (BS)",
            0x000B => "Vertical Tab (VT)",
            0x000C => "Form Feed (FF)",
            0x000E => "Shift Out (SO)",
            0x000F => "Shift In (SI)",
            0x0010 => "Data Link Escape (DLE)",
            0x0011 => "Device Control 1 (DC1)",
            0x0012 => "Device Control 2 (DC2)",
            0x0013 => "Device Control 3 (DC3)",
            0x0014 => "Device Control 4 (DC4)",
            0x0015 => "Negative Acknowledge (NAK)",
            0x0016 => "Synchronous Idle (SYN)",
            0x0017 => "End of Transmission Block (ETB)",
            0x0018 => "Cancel (CAN)",
            0x0019 => "End of Medium (EM)",
            0x001A => "Substitute (SUB)",
            0x001B => "Escape (ESC)",
            0x001C => "File Separator (FS)",
            0x001D => "Group Separator (GS)",
            0x001E => "Record Separator (RS)",
            0x001F => "Unit Separator (US)",
            _ => $"Control Character (U+{codePoint:X4})"
        };
    }

    private string GetUnicodeCharacterName(char c)
    {
        try
        {
            var unicodeCategory = char.GetUnicodeCategory(c);
            return $"{unicodeCategory}";
        }
        catch
        {
            return "Unknown";
        }
    }
}

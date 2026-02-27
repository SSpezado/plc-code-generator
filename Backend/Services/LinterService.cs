using System.Text.RegularExpressions;

namespace PlcGenerator.Api.Services;

public class LintError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? Line { get; set; }
    public string Severity { get; set; } = "error"; // "error" | "warning"
}

public class LintResult
{
    public bool IsValid { get; set; }
    public List<LintError> Errors { get; set; } = new();
    public List<LintError> Warnings { get; set; } = new();
}

public interface ILinterService
{
    LintResult Analyze(string stCode);
}

public class LinterService : ILinterService
{
    // ST IEC 61131-3 keywords
    private static readonly HashSet<string> _keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "IF", "THEN", "ELSE", "ELSIF", "END_IF",
        "FOR", "TO", "BY", "DO", "END_FOR",
        "WHILE", "END_WHILE", "REPEAT", "UNTIL", "END_REPEAT",
        "CASE", "OF", "END_CASE", "RETURN", "EXIT",
        "PROGRAM", "END_PROGRAM", "FUNCTION", "END_FUNCTION",
        "FUNCTION_BLOCK", "END_FUNCTION_BLOCK",
        "VAR", "VAR_INPUT", "VAR_OUTPUT", "VAR_IN_OUT", "VAR_GLOBAL", "END_VAR",
        "TRUE", "FALSE", "AND", "OR", "NOT", "XOR", "MOD"
    };

    // Valid ST data types
    private static readonly HashSet<string> _dataTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "BOOL", "INT", "UINT", "DINT", "UDINT", "LINT",
        "REAL", "LREAL", "TIME", "DATE", "TOD", "DT",
        "STRING", "BYTE", "WORD", "DWORD", "LWORD", "CHAR"
    };

    public LintResult Analyze(string stCode)
    {
        var result = new LintResult { IsValid = true };
        if (string.IsNullOrWhiteSpace(stCode))
        {
            result.IsValid = false;
            result.Errors.Add(new LintError { Code = "E001", Message = "Code block is empty." });
            return result;
        }

        var lines = stCode.Split('\n');

        CheckMissingSemicolons(lines, result);
        CheckUnclosedBlocks(stCode, result);
        CheckVariableDeclarations(stCode, result);
        CheckTypeCompatibility(stCode, result);

        result.IsValid = result.Errors.Count == 0;
        return result;
    }

    private void CheckMissingSemicolons(string[] lines, LintResult result)
    {
        // Assignment or function call lines that should end with ;
        var assignPattern = new Regex(@"^\s*\w[\w.]*\s*:=\s*.+[^;]\s*$");
        for (int i = 0; i < lines.Length; i++)
        {
            var trimmed = lines[i].TrimEnd();
            if (string.IsNullOrWhiteSpace(trimmed)) continue;
            // Skip keywords that open blocks
            bool isBlockKeyword = _keywords.Any(k => Regex.IsMatch(trimmed, $@"^\s*{k}\b", RegexOptions.IgnoreCase));
            if (!isBlockKeyword && assignPattern.IsMatch(trimmed))
            {
                result.Errors.Add(new LintError
                {
                    Code = "E002",
                    Message = $"Missing semicolon",
                    Line = i + 1,
                    Severity = "error"
                });
            }
        }
    }

    private void CheckUnclosedBlocks(string code, LintResult result)
    {
        var openers = new[] { "IF", "FOR", "WHILE", "REPEAT", "CASE", "FUNCTION_BLOCK", "FUNCTION", "PROGRAM", "VAR" };
        var closers = new[] { "END_IF", "END_FOR", "END_WHILE", "END_REPEAT", "END_CASE", "END_FUNCTION_BLOCK", "END_FUNCTION", "END_PROGRAM", "END_VAR" };

        for (int i = 0; i < openers.Length; i++)
        {
            int openCount = Regex.Matches(code, $@"\b{openers[i]}\b", RegexOptions.IgnoreCase).Count;
            int closeCount = Regex.Matches(code, $@"\b{closers[i]}\b", RegexOptions.IgnoreCase).Count;
            if (openCount != closeCount)
            {
                result.Errors.Add(new LintError
                {
                    Code = "E003",
                    Message = $"Unclosed block: '{openers[i]}' opened {openCount} time(s) but '{closers[i]}' found {closeCount} time(s).",
                    Severity = "error"
                });
            }
        }
    }

    private void CheckVariableDeclarations(string code, LintResult result)
    {
        // Extract declared variables from VAR blocks
        var varBlockPattern = new Regex(@"\bVAR\b(.+?)\bEND_VAR\b", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        var declaredVars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match block in varBlockPattern.Matches(code))
        {
            var varLines = block.Groups[1].Value.Split('\n');
            foreach (var line in varLines)
            {
                var m = Regex.Match(line.Trim(), @"^(\w+)\s*:");
                if (m.Success) declaredVars.Add(m.Groups[1].Value);
            }
        }

        if (!declaredVars.Any() && code.Contains(":="))
        {
            result.Warnings.Add(new LintError
            {
                Code = "W001",
                Message = "No VAR block found. All variables should be declared in a VAR...END_VAR section.",
                Severity = "warning"
            });
        }
    }

    private void CheckTypeCompatibility(string code, LintResult result)
    {
        // Detect assignments where a BOOL is compared with a numeric literal
        var boolComparePattern = new Regex(@"\bBOOL\b.+:=\s*\d+\s*;", RegexOptions.IgnoreCase);
        if (boolComparePattern.IsMatch(code))
        {
            result.Errors.Add(new LintError
            {
                Code = "E004",
                Message = "Type mismatch: BOOL variable cannot be assigned a numeric literal. Use TRUE or FALSE.",
                Severity = "error"
            });
        }
    }
}

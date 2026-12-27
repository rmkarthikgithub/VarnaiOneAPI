using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using VarnaiOne.Application.Common.Interfaces;

namespace VarnaiOne.Infrastructure.Services;

public sealed partial class PdfCreditCardBillParser : ICreditCardBillParser
{
    private static readonly (string Name, string[] Tokens)[] BankSignatures =
    [
        ("HDFC Bank", ["hdfc bank", "hdfcbank", "infinia", "regalia", "millennia", "diners club", "tata neu"]),
        ("ICICI Bank", ["icici bank", "icicibank", "amazon pay icici", "coral", "rubyx", "sapphiro", "emeralde"]),
        ("SBI Card", ["sbi card", "sbicard", "sbi cards", "simplyclick", "simplysave", "aurum", "cashback sbi"]),
        ("Axis Bank", ["axis bank", "axisbank", "flipkart axis", "magnus", "atlas", "neo credit", "my zone"]),
        ("Kotak Mahindra", ["kotak mahindra", "kotak bank", "kotak.com", "privy league", "811"]),
        ("IDFC FIRST Bank", ["idfc first", "idfcfirst"]),
        ("IndusInd Bank", ["indusind bank", "indusind"]),
        ("American Express", ["american express", "amex"]),
        ("RBL Bank", ["rbl bank", "rblcard", "bajaj finserv rbl"]),
        ("HSBC", ["hsbc"]),
        ("Standard Chartered", ["standard chartered", "sc.com/in"]),
        ("Citibank", ["citibank", "citi credit"]),
        ("Federal Bank", ["federal bank", "scapia"]),
        ("OneCard", ["onecard", "getonecard", "fpl technologies"]),
    ];

    private static readonly string[] DateFormats =
    [
        "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy",
        "dd/MM/yy", "d/M/yy", "dd-MM-yy", "d-M-yy",
        "dd MMM yyyy", "d MMM yyyy", "dd MMM, yyyy", "d MMM, yyyy",
        "dd-MMM-yyyy", "d-MMM-yyyy", "dd MMM yy", "d MMM yy",
        "dd-MMM-yy", "d-MMM-yy", "dd MMMM yyyy", "d MMMM yyyy",
        "MMM dd, yyyy", "MMM d, yyyy", "MMMM dd, yyyy", "MMMM d, yyyy",
        "yyyy-MM-dd", "dd.MM.yyyy"
    ];

    public async Task<ParsedCreditCardBillResult> ParseAsync(
        Stream pdfStream,
        string fileName,
        string? password = null,
        CancellationToken cancellationToken = default)
    {
        using var ms = new MemoryStream();
        await pdfStream.CopyToAsync(ms, cancellationToken);
        var bytes = ms.ToArray();

        if (bytes.Length < 5 || bytes[0] != (byte)'%' || bytes[1] != (byte)'P' || bytes[2] != (byte)'D' || bytes[3] != (byte)'F')
        {
            return Fail("The uploaded file is not a valid PDF document.");
        }

        PdfDocument? document = null;
        try
        {
            var options = string.IsNullOrEmpty(password)
                ? new ParsingOptions { UseLenientParsing = true }
                : new ParsingOptions { UseLenientParsing = true, Password = password };

            document = PdfDocument.Open(bytes, options);
        }
        catch (Exception ex) when (IsPasswordException(ex))
        {
            var msg = string.IsNullOrEmpty(password)
                ? "This PDF statement is password-protected. Please enter the PDF password (often first 4 letters of name + DOB/DDMM) and try again."
                : "Incorrect PDF password. Please double-check the statement password and try again.";
            return new ParsedCreditCardBillResult(
                Success: false,
                RequiresPassword: true,
                ErrorMessage: msg,
                DetectedBank: null, CardLast4: null, StatementDate: null,
                BillingPeriodStart: null, BillingPeriodEnd: null, PaymentDueDate: null,
                TotalAmountDue: null, MinimumAmountDue: null, MonthlyEmiTotal: null,
                CreditLimit: null, AvailableCredit: null,
                EmiItems: [], Warnings: [], Confidence: "none", PageCount: 0, MatchedLinesPreview: null);
        }
        catch (Exception ex)
        {
            return Fail($"Could not read PDF file: {ex.Message}");
        }

        using (document)
        {
            var allLines = new List<string>();
            var pageCount = document.NumberOfPages;
            var matched = new List<string>();
            var warnings = new List<string>();

            foreach (var page in document.GetPages())
            {
                cancellationToken.ThrowIfCancellationRequested();
                allLines.AddRange(ExtractVisualLines(page));
            }

            if (allLines.Count == 0)
            {
                return Fail("No readable text was found in this PDF. It may be a scanned image statement.");
            }

            var fullText = string.Join('\n', allLines);
            var lowerFull = fullText.ToLowerInvariant();

            var bank = DetectBank(lowerFull);
            var last4 = ExtractCardLast4(allLines, matched);
            var statementDate = ExtractLabeledDate(allLines, StatementDateRegex(), matched);
            var dueDate = ExtractLabeledDate(allLines, DueDateRegex(), matched);
            var (periodStart, periodEnd) = ExtractBillingPeriod(fullText, matched);
            var totalDue = ExtractLabeledAmount(allLines, TotalDueRegex(), TotalDueExcludeRegex(), matched);
            var minDue = ExtractLabeledAmount(allLines, MinDueRegex(), null, matched);
            var creditLimit = ExtractLabeledAmount(allLines, CreditLimitRegex(), CreditLimitExcludeRegex(), matched);
            var availableCredit = ExtractLabeledAmount(allLines, AvailableCreditRegex(), null, matched);
            var emiItems = ExtractEmiItems(allLines, matched);
            decimal? monthlyEmiTotal = emiItems.Count > 0 ? emiItems.Sum(x => x.Amount) : null;

            // Sanity checks & helpful warnings
            if (totalDue is null)
                warnings.Add("Total Amount Due could not be auto-detected — please enter or confirm it manually.");
            if (minDue is null)
                warnings.Add("Minimum Amount Due could not be auto-detected — please confirm it manually.");
            if (dueDate is null)
                warnings.Add("Payment Due Date could not be auto-detected.");
            if (minDue.HasValue && totalDue.HasValue && minDue.Value > totalDue.Value)
                warnings.Add("Minimum Due appears greater than Total Due — please review both amounts before saving.");
            if (monthlyEmiTotal is null)
                warnings.Add("No converted EMI lines were detected in this statement (set Monthly EMI to 0 if none).");

            var score = 0;
            if (totalDue.HasValue) score += 3;
            if (minDue.HasValue) score += 2;
            if (dueDate.HasValue) score += 2;
            if (statementDate.HasValue) score += 1;
            if (last4 is not null) score += 1;
            if (creditLimit.HasValue) score += 1;

            var confidence = score >= 8 ? "high" : score >= 5 ? "medium" : "low";
            var preview = matched.Count > 0
                ? string.Join('\n', matched.Distinct().Take(18))
                : string.Join('\n', allLines.Take(12));

            return new ParsedCreditCardBillResult(
                Success: true,
                RequiresPassword: false,
                ErrorMessage: null,
                DetectedBank: bank,
                CardLast4: last4,
                StatementDate: statementDate,
                BillingPeriodStart: periodStart,
                BillingPeriodEnd: periodEnd,
                PaymentDueDate: dueDate,
                TotalAmountDue: totalDue,
                MinimumAmountDue: minDue,
                MonthlyEmiTotal: monthlyEmiTotal,
                CreditLimit: creditLimit,
                AvailableCredit: availableCredit,
                EmiItems: emiItems,
                Warnings: warnings,
                Confidence: confidence,
                PageCount: pageCount,
                MatchedLinesPreview: preview);
        }
    }

    private static bool IsPasswordException(Exception ex)
    {
        var typeName = ex.GetType().Name;
        if (typeName.Contains("Encrypt", StringComparison.OrdinalIgnoreCase) ||
            typeName.Contains("Password", StringComparison.OrdinalIgnoreCase))
            return true;

        var msg = ex.Message;
        return msg.Contains("password", StringComparison.OrdinalIgnoreCase) ||
               msg.Contains("encrypted", StringComparison.OrdinalIgnoreCase) ||
               msg.Contains("decrypt", StringComparison.OrdinalIgnoreCase);
    }

    private static List<string> ExtractVisualLines(Page page)
    {
        var words = page.GetWords().ToList();
        if (words.Count == 0)
        {
            return page.Text
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }

        // Group words sharing roughly the same baseline (PDF Y increases bottom->top)
        var sorted = words
            .OrderByDescending(w => Math.Round(w.BoundingBox.Bottom, 1))
            .ThenBy(w => w.BoundingBox.Left)
            .ToList();

        var groups = new List<(double Y, List<Word> Words)>();
        foreach (var word in sorted)
        {
            var y = word.BoundingBox.Bottom;
            var match = groups.FirstOrDefault(g => Math.Abs(g.Y - y) <= 3.5);
            if (match.Words is not null)
            {
                match.Words.Add(word);
            }
            else
            {
                groups.Add((y, [word]));
            }
        }

        var lines = new List<string>(groups.Count);
        foreach (var (_, grpWords) in groups)
        {
            var ordered = grpWords.OrderBy(w => w.BoundingBox.Left).ToList();
            var sb = new StringBuilder();
            double? prevRight = null;
            foreach (var w in ordered)
            {
                if (prevRight.HasValue)
                {
                    var gap = w.BoundingBox.Left - prevRight.Value;
                    sb.Append(gap > 14 ? "  " : " ");
                }
                sb.Append(w.Text);
                prevRight = w.BoundingBox.Right;
            }
            var line = NormalizeSpaces(sb.ToString());
            if (!string.IsNullOrWhiteSpace(line))
                lines.Add(line);
        }

        return lines;
    }

    private static string? DetectBank(string lowerFull)
    {
        foreach (var (name, tokens) in BankSignatures)
        {
            if (tokens.Any(t => lowerFull.Contains(t, StringComparison.Ordinal)))
                return name;
        }
        return null;
    }

    private static string? ExtractCardLast4(List<string> lines, List<string> matched)
    {
        foreach (var line in lines)
        {
            var m = CardLast4Regex().Match(line);
            if (m.Success)
            {
                matched.Add($"Card #: {line}");
                return m.Groups["digits"].Value;
            }
        }
        foreach (var line in lines)
        {
            var m = MaskedCardFallbackRegex().Match(line);
            if (m.Success)
            {
                matched.Add($"Card #: {line}");
                return m.Groups["digits"].Value;
            }
        }
        return null;
    }

    private static DateOnly? ExtractLabeledDate(List<string> lines, Regex labelRegex, List<string> matched)
    {
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            var m = labelRegex.Match(line);
            if (!m.Success) continue;

            // 1. Check same line after label
            var tail = line[(m.Index + m.Length)..];
            var dt = TryFindDate(tail);
            if (dt.HasValue)
            {
                matched.Add($"Date: {line}");
                return dt;
            }

            // 2. Check next 1-2 lines (tabular header boxes where label is above value)
            var columnIndex = FindColumnIndex(line, m.Index);
            for (var offset = 1; offset <= 2 && i + offset < lines.Count; offset++)
            {
                var nextLine = lines[i + offset];
                var candidateDates = FindAllDates(nextLine);
                if (candidateDates.Count == 1)
                {
                    matched.Add($"Date: {line} => {nextLine}");
                    return candidateDates[0];
                }
                if (candidateDates.Count > 1 && columnIndex < candidateDates.Count)
                {
                    matched.Add($"Date: {line} => {nextLine}");
                    return candidateDates[columnIndex];
                }
            }
        }
        return null;
    }

    private static (DateOnly? Start, DateOnly? End) ExtractBillingPeriod(string fullText, List<string> matched)
    {
        var m = BillingPeriodRegex().Match(fullText);
        if (!m.Success) return (null, null);

        var s = ParseDateString(m.Groups["start"].Value);
        var e = ParseDateString(m.Groups["end"].Value);
        if (s.HasValue && e.HasValue)
            matched.Add($"Period: {m.Value.Trim()}");
        return (s, e);
    }

    private static decimal? ExtractLabeledAmount(List<string> lines, Regex labelRegex, Regex? excludeRegex, List<string> matched)
    {
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            if (excludeRegex is not null && excludeRegex.IsMatch(line))
                continue;

            var m = labelRegex.Match(line);
            if (!m.Success) continue;

            // 1. Check same line after the label
            var tail = line[(m.Index + m.Length)..];
            var sameLineAmount = TryFindFirstAmount(tail);
            if (sameLineAmount.HasValue)
            {
                matched.Add($"Amount: {line}");
                return sameLineAmount;
            }

            // 2. Check next 1-2 lines (column header layout, e.g., HDFC / ICICI summary boxes)
            var columnIndex = FindColumnIndex(line, m.Index);
            for (var offset = 1; offset <= 2 && i + offset < lines.Count; offset++)
            {
                var nextLine = lines[i + offset];
                var amounts = FindAllAmounts(nextLine);
                if (amounts.Count == 1)
                {
                    matched.Add($"Amount: {line} => {nextLine}");
                    return amounts[0];
                }
                if (amounts.Count > 1 && columnIndex < amounts.Count)
                {
                    matched.Add($"Amount: {line} => {nextLine}");
                    return amounts[columnIndex];
                }
            }
        }
        return null;
    }

    private static List<ParsedCreditCardEmiItem> ExtractEmiItems(List<string> lines, List<string> matched)
    {
        var items = new List<ParsedCreditCardEmiItem>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (!EmiLineRegex().IsMatch(line)) continue;
            if (EmiExcludeLineRegex().IsMatch(line)) continue;

            var amounts = FindAllAmounts(line);
            if (amounts.Count == 0) continue;

            // In credit card statements, transaction/installment amount is typically the rightmost monetary figure on the line
            var amount = amounts[^1];
            if (amount <= 0m || amount > 5_000_000m) continue;

            // Ignore summary credit lines ("CR" immediately after the amount)
            if (CreditSuffixRegex().IsMatch(line)) continue;

            var cleanDesc = CleanEmiDescription(line);
            if (cleanDesc.Length < 3) continue;

            // Extract tenure hint AFTER stripping dates so "05/12/2026" is never mistaken for "05/12"
            var tenureMatch = TenureHintRegex().Match(cleanDesc);
            var tenureHint = tenureMatch.Success ? tenureMatch.Value.Trim() : null;

            var key = $"{cleanDesc}|{amount:0.00}";
            if (!seen.Add(key)) continue;

            items.Add(new ParsedCreditCardEmiItem(cleanDesc, amount, tenureHint));
            matched.Add($"EMI: {line}");
        }

        return items;
    }

    private static int FindColumnIndex(string headerLine, int labelStartIndex)
    {
        // Split header by double-spaces (visual column separator created during extraction)
        var parts = Regex.Split(headerLine, @"\s{2,}");
        if (parts.Length <= 1) return 0;

        var pos = 0;
        for (var i = 0; i < parts.Length; i++)
        {
            var nextPos = headerLine.IndexOf(parts[i], pos, StringComparison.Ordinal);
            if (nextPos >= 0 && labelStartIndex >= nextPos && labelStartIndex < nextPos + parts[i].Length + 2)
                return i;
            if (nextPos >= 0) pos = nextPos + parts[i].Length;
        }
        return 0;
    }

    private static DateOnly? TryFindDate(string text)
    {
        var list = FindAllDates(text);
        return list.Count > 0 ? list[0] : null;
    }

    private static List<DateOnly> FindAllDates(string text)
    {
        var result = new List<DateOnly>();
        foreach (Match m in DateTokenRegex().Matches(text))
        {
            var dt = ParseDateString(m.Value);
            if (dt.HasValue) result.Add(dt.Value);
        }
        return result;
    }

    private static DateOnly? ParseDateString(string raw)
    {
        var cleaned = Regex.Replace(raw.Trim(), @"\s+", " ")
            .Replace("Sept ", "Sep ", StringComparison.OrdinalIgnoreCase);
        if (DateOnly.TryParseExact(cleaned, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
        {
            if (d.Year is >= 2015 and <= 2035) return d;
        }
        return null;
    }

    private static decimal? TryFindFirstAmount(string text)
    {
        var list = FindAllAmounts(text);
        return list.Count > 0 ? list[0] : null;
    }

    private static List<decimal> FindAllAmounts(string text)
    {
        var result = new List<decimal>();
        foreach (Match m in AmountTokenRegex().Matches(text))
        {
            var raw = m.Groups["num"].Value.Replace(",", string.Empty).Trim();
            if (decimal.TryParse(raw, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var val))
            {
                if (val >= 0m && val <= 100_000_000m)
                    result.Add(Math.Round(val, 2));
            }
        }
        return result;
    }

    private static string CleanEmiDescription(string line)
    {
        var stripped = DateTokenRegex().Replace(line, " ");
        stripped = AmountTokenRegex().Replace(stripped, " ");
        stripped = Regex.Replace(stripped, @"\b(DR|Dr|CR|Cr|INR|Rs\.?)\b", " ");
        stripped = NormalizeSpaces(stripped).Trim(' ', '-', '|', ':');
        return stripped.Length > 100 ? stripped[..100] : stripped;
    }

    private static string NormalizeSpaces(string input) =>
        Regex.Replace(input.Trim(), @"[ \t]{3,}", "  ");

    private static ParsedCreditCardBillResult Fail(string message) =>
        new(false, false, message, null, null, null, null, null, null, null, null, null, null, null,
            [], [], "none", 0, null);

    // ─── Compiled Regexes ────────────────────────────────────────────────────
    [GeneratedRegex(@"(?:card\s*(?:no|number|#)|primary\s*card|ending\s*(?:in|with)?)\D{0,24}(?:\d{4,6}[\s-]*)?(?:[X*•]{2,}[\s-]*)+(?<digits>\d{4})\b", RegexOptions.IgnoreCase)]
    private static partial Regex CardLast4Regex();

    [GeneratedRegex(@"\b(?:\d{4,6}[\s-]*)?(?:[X*•]{4}[\s-]?){1,3}(?<digits>\d{4})\b", RegexOptions.IgnoreCase)]
    private static partial Regex MaskedCardFallbackRegex();

    [GeneratedRegex(@"(?:statement\s*date|bill\s*date|billing\s*date|date\s*of\s*statement)\s*[:\-]?", RegexOptions.IgnoreCase)]
    private static partial Regex StatementDateRegex();

    [GeneratedRegex(@"(?:payment\s*due\s*date|due\s*date|pay\s*by\s*date|last\s*date\s*(?:for|of)\s*payment)\s*[:\-]?", RegexOptions.IgnoreCase)]
    private static partial Regex DueDateRegex();

    [GeneratedRegex(@"(?:statement\s*period|billing\s*period|billing\s*cycle)\s*[:\-]?\s*(?<start>\d{1,2}[\/\-\s][A-Za-z0-9]{2,9}[\/\-\s,]{1,2}\d{2,4})\s*(?:to|\-|–|—)\s*(?<end>\d{1,2}[\/\-\s][A-Za-z0-9]{2,9}[\/\-\s,]{1,2}\d{2,4})", RegexOptions.IgnoreCase)]
    private static partial Regex BillingPeriodRegex();

    [GeneratedRegex(@"(?:total\s*amount\s*due|total\s*dues|total\s*balance\s*due|new\s*balance|closing\s*balance|total\s*payable)\s*[:\-]?", RegexOptions.IgnoreCase)]
    private static partial Regex TotalDueRegex();

    [GeneratedRegex(@"previous|opening|reward|point|cashback|gst|tax|minimum", RegexOptions.IgnoreCase)]
    private static partial Regex TotalDueExcludeRegex();

    [GeneratedRegex(@"(?:minimum\s*(?:amount|payment|amt\.?)\s*due|min\.?\s*(?:amount|amt\.?|payment)\s*due|minimum\s*dues)\s*[:\-]?", RegexOptions.IgnoreCase)]
    private static partial Regex MinDueRegex();

    [GeneratedRegex(@"(?:total\s*credit\s*limit|credit\s*limit)\s*[:\-]?", RegexOptions.IgnoreCase)]
    private static partial Regex CreditLimitRegex();

    [GeneratedRegex(@"available\s*credit|cash\s*limit|available\s*cash|international\s*limit", RegexOptions.IgnoreCase)]
    private static partial Regex CreditLimitExcludeRegex();

    [GeneratedRegex(@"(?:available\s*credit(?:\s*limit)?)\s*[:\-]?", RegexOptions.IgnoreCase)]
    private static partial Regex AvailableCreditRegex();

    [GeneratedRegex(@"\b(?:emi|install?ment|smart\s*emi|flexipay|loan\s*on\s*card|encash|merchant\s*emi|easy\s*emi|insta\s*loan|quick\s*loan)\b", RegexOptions.IgnoreCase)]
    private static partial Regex EmiLineRegex();

    [GeneratedRegex(@"\b(?:interest\s*rate|processing\s*fee\s*waiver|emi\s*conversion|available\s*emi|convert\s*(?:to|into)\s*emi|terms\s*&\s*conditions|page\s*\d+|outstanding\s*principal|balance\s*transfer\s*offer)\b", RegexOptions.IgnoreCase)]
    private static partial Regex EmiExcludeLineRegex();

    [GeneratedRegex(@"\b(?:\d{1,2}\s*/\s*\d{1,2})\b")]
    private static partial Regex TenureHintRegex();

    [GeneratedRegex(@"\d[\d,]*\.\d{2}\s*(?:CR|Cr)\b")]
    private static partial Regex CreditSuffixRegex();

    [GeneratedRegex(@"\b(?:\d{1,2}[\/\-\.]\d{1,2}[\/\-\.]\d{2,4}|\d{1,2}[\s\-][A-Za-z]{3,9}[\s\-,]{1,2}\d{2,4}|[A-Za-z]{3,9}\s+\d{1,2},\s*\d{4}|\d{4}-\d{2}-\d{2})\b")]
    private static partial Regex DateTokenRegex();

    [GeneratedRegex(@"(?:₹|Rs\.?|INR)?\s*(?<num>\d{1,3}(?:,\d{2,3})+(?:\.\d{1,2})|\d{1,9}\.\d{2})\b", RegexOptions.IgnoreCase)]
    private static partial Regex AmountTokenRegex();
}

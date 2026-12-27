using VarnaiOne.Domain.Entities.Loans;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Application.Common.Interfaces;

public sealed record ExportResult(byte[] Content, string ContentType, string FileName);

public interface IExportService
{
    Task<ExportResult> ExportModuleAsync(string module, string format, CancellationToken cancellationToken = default);
}

public sealed record EmiScheduleRow(
    int InstallmentNumber,
    DateOnly DueDate,
    decimal EmiAmount,
    decimal PrincipalComponent,
    decimal InterestComponent);

public interface IEmiCalculatorService
{
    decimal CalculateEmi(decimal principal, decimal annualRatePercent, int tenureMonths, InterestType interestType);
    IReadOnlyList<EmiScheduleRow> GenerateSchedule(LoanAccount loan);
}

public sealed record AggregatedAlertItem(
    string Id,
    string SourceModule,
    string Category,
    string Title,
    string Subtitle,
    DateOnly DueDate,
    int DaysRemaining,
    string Severity, // "critical" | "warning" | "info"
    decimal? Amount = null,
    Guid? SourceEntityId = null);

public interface IAlertAggregatorService
{
    Task<IReadOnlyList<AggregatedAlertItem>> GetUpcomingAlertsAsync(
        int lookaheadDays = 30,
        CancellationToken cancellationToken = default);
}

public interface IFcmNotificationService
{
    Task<int> SendToFamilyAsync(
        string familyId,
        string title,
        string body,
        Dictionary<string, string>? data = null,
        CancellationToken cancellationToken = default);
}

public sealed record ParsedCreditCardEmiItem(
    string Description,
    decimal Amount,
    string? TenureHint = null);

public sealed record ParsedCreditCardBillResult(
    bool Success,
    bool RequiresPassword,
    string? ErrorMessage,
    string? DetectedBank,
    string? CardLast4,
    DateOnly? StatementDate,
    DateOnly? BillingPeriodStart,
    DateOnly? BillingPeriodEnd,
    DateOnly? PaymentDueDate,
    decimal? TotalAmountDue,
    decimal? MinimumAmountDue,
    decimal? MonthlyEmiTotal,
    decimal? CreditLimit,
    decimal? AvailableCredit,
    IReadOnlyList<ParsedCreditCardEmiItem> EmiItems,
    IReadOnlyList<string> Warnings,
    string Confidence,
    int PageCount,
    string? MatchedLinesPreview);

public interface ICreditCardBillParser
{
    Task<ParsedCreditCardBillResult> ParseAsync(
        Stream pdfStream,
        string fileName,
        string? password = null,
        CancellationToken cancellationToken = default);
}

using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Domain.Entities.Loans;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Infrastructure.Services;

public sealed class EmiCalculatorService : IEmiCalculatorService
{
    public decimal CalculateEmi(decimal principal, decimal annualRatePercent, int tenureMonths, InterestType interestType)
    {
        if (principal <= 0 || tenureMonths <= 0)
            return 0m;

        var years = tenureMonths / 12m;
        var monthlyRate = (double)(annualRatePercent / 12m / 100m);

        switch (interestType)
        {
            case InterestType.Flat:
            case InterestType.Simple:
                var totalInterest = principal * (annualRatePercent / 100m) * years;
                return Math.Round((principal + totalInterest) / tenureMonths, 2);

            case InterestType.Reducing:
            default:
                if (monthlyRate <= 0)
                    return Math.Round(principal / tenureMonths, 2);

                var factor = Math.Pow(1 + monthlyRate, tenureMonths);
                var emi = (double)principal * monthlyRate * factor / (factor - 1);
                return Math.Round((decimal)emi, 2);
        }
    }

    public IReadOnlyList<EmiScheduleRow> GenerateSchedule(LoanAccount loan)
    {
        var rows = new List<EmiScheduleRow>(Math.Max(loan.TenureMonths, 0));
        if (loan.TenureMonths <= 0 || loan.PrincipalAmount <= 0)
            return rows;

        var emi = loan.EmiAmount > 0
            ? loan.EmiAmount
            : CalculateEmi(loan.PrincipalAmount, loan.InterestRatePercent, loan.TenureMonths, loan.InterestType);

        var remaining = loan.PrincipalAmount;
        var monthlyRate = loan.InterestRatePercent / 12m / 100m;
        var dueDay = Math.Clamp(loan.EmiDueDay <= 0 ? loan.StartDate.Day : loan.EmiDueDay, 1, 28);

        var flatPrincipal = Math.Round(loan.PrincipalAmount / loan.TenureMonths, 2);
        var flatInterest = Math.Max(0m, Math.Round(emi - flatPrincipal, 2));

        for (var i = 1; i <= loan.TenureMonths; i++)
        {
            var baseMonth = loan.StartDate.AddMonths(i);
            var dueDate = new DateOnly(baseMonth.Year, baseMonth.Month, Math.Min(dueDay, DateTime.DaysInMonth(baseMonth.Year, baseMonth.Month)));

            decimal interestComponent;
            decimal principalComponent;

            if (loan.InterestType is InterestType.Flat or InterestType.Simple)
            {
                principalComponent = i == loan.TenureMonths ? remaining : flatPrincipal;
                interestComponent = flatInterest;
            }
            else
            {
                interestComponent = Math.Round(remaining * monthlyRate, 2);
                principalComponent = i == loan.TenureMonths
                    ? remaining
                    : Math.Min(remaining, Math.Max(0m, Math.Round(emi - interestComponent, 2)));
            }

            remaining = Math.Max(0m, remaining - principalComponent);
            var actualEmi = i == loan.TenureMonths
                ? Math.Round(principalComponent + interestComponent, 2)
                : emi;

            rows.Add(new EmiScheduleRow(i, dueDate, actualEmi, principalComponent, interestComponent));
        }

        return rows;
    }
}

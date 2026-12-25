using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using VarnaiOne.Application.Common.Interfaces;
using VarnaiOne.Application.Common.Models;
using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Entities.Insurance;
using VarnaiOne.Domain.Enums;

namespace VarnaiOneAPI.Controllers;

[Route("api/[controller]")]
[Route("api/v1/[controller]")]
public sealed class InsuranceController : BaseApiController
{
    private readonly IVarnaiOneDbContext _db;
    private readonly IAuditLogService _audit;

    public InsuranceController(IVarnaiOneDbContext db, IAuditLogService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> GetPolicies(CancellationToken ct)
    {
        var policies = await _db.InsurancePolicies.AsNoTracking()
            .Include(p => p.InsuredMember)
            .Include(p => p.AgentContact)
            .OrderBy(p => p.RenewalDueDate)
            .ToListAsync(ct);

        return OkData<object>(new
        {
            totalSumAssured = policies.Where(p => p.Status == PolicyStatus.Active).Sum(p => p.SumAssured),
            activeCount = policies.Count(p => p.Status == PolicyStatus.Active),
            items = policies.Select(p => new
            {
                p.Id, p.PolicyType, p.Provider,
                maskedPolicyNumber = MaskingHelper.MaskIdentifier(p.PolicyNumberLast4),
                p.InsuredMemberId, insuredMemberName = p.InsuredMember.Name,
                p.NomineeName, p.SumAssured, p.PremiumAmount, p.PaymentFrequency,
                p.StartDate, p.RenewalDueDate, p.AgentContactId,
                agentName = p.AgentContact?.Name, p.DocumentUrl, p.Status
            })
        });
    }

    [HttpPost("{id:guid}/reveal")]
    [EnableRateLimiting("SensitivePolicy")]
    public async Task<ActionResult<ApiResponse<object>>> RevealPolicy(Guid id, CancellationToken ct)
    {
        var policy = await _db.InsurancePolicies.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        if (policy is null) return NotFoundData<object>();

        await _audit.LogAsync(AuditAction.Reveal, "insurance", nameof(InsurancePolicy), id.ToString(), cancellationToken: ct);
        return OkData<object>(new { policy.Id, policy.PolicyNumber, policy.Notes });
    }

    public sealed record CreatePolicyRequest(
        InsurancePolicyType PolicyType, string Provider, string PolicyNumber, Guid InsuredMemberId,
        string? NomineeName, decimal SumAssured, decimal PremiumAmount, PaymentFrequency PaymentFrequency,
        DateOnly StartDate, DateOnly RenewalDueDate, Guid? AgentContactId, string? DocumentUrl, string? Notes);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<object>>> CreatePolicy([FromBody] CreatePolicyRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.InsuredMemberId, ct))
            return BadRequestData<object>("Invalid insured member reference.");
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.AgentContactId, ct))
            return BadRequestData<object>("Invalid agent contact reference.");
        var policy = new InsurancePolicy
        {
            PolicyType = req.PolicyType, Provider = req.Provider.Trim(),
            PolicyNumber = req.PolicyNumber.Trim(),
            PolicyNumberLast4 = MaskingHelper.ExtractLast4(req.PolicyNumber),
            InsuredMemberId = req.InsuredMemberId, NomineeName = req.NomineeName?.Trim(),
            SumAssured = req.SumAssured, PremiumAmount = req.PremiumAmount,
            PaymentFrequency = req.PaymentFrequency, StartDate = req.StartDate,
            RenewalDueDate = req.RenewalDueDate, AgentContactId = req.AgentContactId,
            DocumentUrl = req.DocumentUrl?.Trim(), Status = PolicyStatus.Active,
            Notes = req.Notes?.Trim()
        };
        _db.InsurancePolicies.Add(policy);
        await _db.SaveChangesAsync(ct);
        return CreatedData<object>(new { policy.Id, maskedPolicyNumber = MaskingHelper.MaskIdentifier(policy.PolicyNumberLast4) }, "Insurance policy added.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdatePolicy(Guid id, [FromBody] CreatePolicyRequest req, CancellationToken ct)
    {
        if (!await ExistsInTenantAsync(_db.FamilyMembers, req.InsuredMemberId, ct))
            return BadRequestData<object>("Invalid insured member reference.");
        if (!await ExistsInTenantAsync(_db.DirectoryContacts, req.AgentContactId, ct))
            return BadRequestData<object>("Invalid agent contact reference.");
        var policy = await _db.InsurancePolicies.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (policy is null) return NotFoundData<object>("Policy not found.");
        policy.PolicyType = req.PolicyType;
        policy.Provider = req.Provider.Trim();
        if (!string.IsNullOrWhiteSpace(req.PolicyNumber))
        {
            policy.PolicyNumber = req.PolicyNumber.Trim();
            policy.PolicyNumberLast4 = MaskingHelper.ExtractLast4(req.PolicyNumber);
        }
        policy.InsuredMemberId = req.InsuredMemberId;
        policy.NomineeName = req.NomineeName?.Trim();
        policy.SumAssured = req.SumAssured;
        policy.PremiumAmount = req.PremiumAmount;
        policy.PaymentFrequency = req.PaymentFrequency;
        policy.StartDate = req.StartDate;
        policy.RenewalDueDate = req.RenewalDueDate;
        policy.AgentContactId = req.AgentContactId;
        policy.DocumentUrl = req.DocumentUrl?.Trim();
        policy.Notes = req.Notes?.Trim();
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { policy.Id }, "Policy updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeletePolicy(Guid id, CancellationToken ct)
    {
        var policy = await _db.InsurancePolicies.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (policy is null) return NotFoundData<object>();
        _db.InsurancePolicies.Remove(policy);
        await _db.SaveChangesAsync(ct);
        return OkData<object>(new { id }, "Policy archived.");
    }
}

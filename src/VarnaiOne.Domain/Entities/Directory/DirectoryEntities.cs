using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Directory;

public sealed class DirectoryContact : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DirectoryRole Role { get; set; } = DirectoryRole.ServiceExecutive;
    public string? CompanyName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? AlternatePhone { get; set; }
    public string? Email { get; set; }
    public string? Location { get; set; }
    public decimal? Rating { get; set; }
    public bool IsPreferred { get; set; }
    public string? Notes { get; set; }
}

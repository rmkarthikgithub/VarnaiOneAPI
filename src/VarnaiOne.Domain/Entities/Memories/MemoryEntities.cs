using VarnaiOne.Domain.Common;
using VarnaiOne.Domain.Enums;

namespace VarnaiOne.Domain.Entities.Memories;

public sealed class FamilyTrip : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal? BudgetAmount { get; set; }
    public decimal? ActualSpentAmount { get; set; }
    public string? ItineraryNotes { get; set; }
    public string? LinkedExpenseNotes { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public TripStatus Status { get; set; } = TripStatus.Planned;

    public ICollection<MemoryItem> Memories { get; set; } = [];
}

public sealed class MemoryItem : BaseEntity
{
    public Guid? TripId { get; set; }
    public FamilyTrip? Trip { get; set; }

    public DateOnly MemoryDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Tags { get; set; }
    public string? AlbumUrl { get; set; }
    public string? Location { get; set; }
}

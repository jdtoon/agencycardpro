namespace AgencyCardPro.Modules.Bookings.Entities;

public enum GuestType
{
    Adult,
    Child,
    Infant,
    Leader,
    FOC
}

public class RoomingListEntry
{
    public int Id { get; set; }
    
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }
    
    public int SortOrder { get; set; }
    
    // Guest details
    public string? Title { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public GuestType GuestType { get; set; } = GuestType.Adult;
    
    // Travel/admin details
    public string? Nationality { get; set; }
    public string? PassportNumber { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    
    // Room allocation
    public string? RoomLabel { get; set; }
    public string? RoomType { get; set; }
    public string? ShareWith { get; set; }
    
    // Notes
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

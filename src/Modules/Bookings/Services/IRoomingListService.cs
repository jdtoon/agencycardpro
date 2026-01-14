using AgencyCardPro.Modules.Bookings.Entities;
using System.Text;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IRoomingListService
{
    Task<List<RoomingListEntry>> GetEntriesAsync(int bookingId);
    Task<RoomingListEntry?> GetEntryAsync(int id);
    Task<RoomingListEntry> AddEntryAsync(int bookingId, RoomingListEntryDto dto);
    Task<RoomingListEntry> UpdateEntryAsync(int id, RoomingListEntryDto dto);
    Task DeleteEntryAsync(int id);
    Task<byte[]> ExportCsvAsync(int bookingId);
}

public record RoomingListEntryDto
{
    public string? Title { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public GuestType GuestType { get; set; } = GuestType.Adult;
    public string? Nationality { get; set; }
    public string? PassportNumber { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? RoomLabel { get; set; }
    public string? RoomType { get; set; }
    public string? ShareWith { get; set; }
    public string? Notes { get; set; }
}

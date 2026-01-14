using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace AgencyCardPro.Modules.Bookings.Services;

public class RoomingListService : IRoomingListService
{
    private readonly AppDbContext _context;

    public RoomingListService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomingListEntry>> GetEntriesAsync(int bookingId)
    {
        return await _context.RoomingListEntries
            .Where(e => e.BookingId == bookingId)
            .OrderBy(e => e.SortOrder)
            .ToListAsync();
    }

    public async Task<RoomingListEntry?> GetEntryAsync(int id)
    {
        return await _context.RoomingListEntries.FindAsync(id);
    }

    public async Task<RoomingListEntry> AddEntryAsync(int bookingId, RoomingListEntryDto dto)
    {
        // Get next sort order
        var maxSortOrder = await _context.RoomingListEntries
            .Where(e => e.BookingId == bookingId)
            .MaxAsync(e => (int?)e.SortOrder) ?? 0;

        var entry = new RoomingListEntry
        {
            BookingId = bookingId,
            SortOrder = maxSortOrder + 1,
            Title = dto.Title,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            GuestType = dto.GuestType,
            Nationality = dto.Nationality,
            PassportNumber = dto.PassportNumber,
            DateOfBirth = dto.DateOfBirth,
            RoomLabel = dto.RoomLabel,
            RoomType = dto.RoomType,
            ShareWith = dto.ShareWith,
            Notes = dto.Notes
        };

        _context.RoomingListEntries.Add(entry);
        await _context.SaveChangesAsync();

        return entry;
    }

    public async Task<RoomingListEntry> UpdateEntryAsync(int id, RoomingListEntryDto dto)
    {
        var entry = await _context.RoomingListEntries.FindAsync(id);
        if (entry == null)
            throw new InvalidOperationException("Rooming list entry not found");

        entry.Title = dto.Title;
        entry.FirstName = dto.FirstName;
        entry.LastName = dto.LastName;
        entry.GuestType = dto.GuestType;
        entry.Nationality = dto.Nationality;
        entry.PassportNumber = dto.PassportNumber;
        entry.DateOfBirth = dto.DateOfBirth;
        entry.RoomLabel = dto.RoomLabel;
        entry.RoomType = dto.RoomType;
        entry.ShareWith = dto.ShareWith;
        entry.Notes = dto.Notes;
        entry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return entry;
    }

    public async Task DeleteEntryAsync(int id)
    {
        var entry = await _context.RoomingListEntries.FindAsync(id);
        if (entry == null)
            throw new InvalidOperationException("Rooming list entry not found");

        _context.RoomingListEntries.Remove(entry);
        await _context.SaveChangesAsync();
    }

    public async Task<byte[]> ExportCsvAsync(int bookingId)
    {
        var entries = await GetEntriesAsync(bookingId);
        var csv = new StringBuilder();

        // Header
        csv.AppendLine("No,Title,First Name,Last Name,Guest Type,Nationality,Passport Number,Date of Birth,Room Label,Room Type,Share With,Notes");

        // Rows
        for (int i = 0; i < entries.Count; i++)
        {
            var e = entries[i];
            csv.AppendLine(
                $"{i + 1}," +
                $"\"{EscapeCsv(e.Title)}\"," +
                $"\"{EscapeCsv(e.FirstName)}\"," +
                $"\"{EscapeCsv(e.LastName)}\"," +
                $"\"{e.GuestType}\"," +
                $"\"{EscapeCsv(e.Nationality)}\"," +
                $"\"{EscapeCsv(e.PassportNumber)}\"," +
                $"\"{(e.DateOfBirth?.ToString("yyyy-MM-dd") ?? "")}\"," +
                $"\"{EscapeCsv(e.RoomLabel)}\"," +
                $"\"{EscapeCsv(e.RoomType)}\"," +
                $"\"{EscapeCsv(e.ShareWith)}\"," +
                $"\"{EscapeCsv(e.Notes)}\""
            );
        }

        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        // Escape double quotes by doubling them
        return value.Replace("\"", "\"\"");
    }
}

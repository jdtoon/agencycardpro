namespace AgencyCardPro.Modules.Bookings.Services;

public class BookingListItemDto
{
    public int Id { get; set; }
    public string BookingRef { get; set; } = "";
    public string ClientName { get; set; } = "";
    public string Status { get; set; } = "";
}

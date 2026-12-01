using System.Text.Json.Serialization;

namespace ApiTests.Models;

/// <summary>Відповідь на POST /booking: { "bookingid": 1, "booking": { ... } }</summary>
public class CreatedBooking
{
    [JsonPropertyName("bookingid")]
    public int BookingId { get; set; }

    [JsonPropertyName("booking")]
    public Booking Booking { get; set; } = new();
}

/// <summary>Елемент списку GET /booking: [ { "bookingid": 1 }, ... ]</summary>
public class BookingIdItem
{
    [JsonPropertyName("bookingid")]
    public int BookingId { get; set; }
}

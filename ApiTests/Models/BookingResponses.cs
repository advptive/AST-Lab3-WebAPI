using System.Text.Json.Serialization;

namespace ApiTests.Models;

//відповідь post /booking: id + саме бронювання
public class CreatedBooking
{
    [JsonPropertyName("bookingid")]
    public int BookingId { get; set; }

    [JsonPropertyName("booking")]
    public Booking Booking { get; set; } = new();
}

//елемент списку get /booking
public class BookingIdItem
{
    [JsonPropertyName("bookingid")]
    public int BookingId { get; set; }
}

using ApiTests.Models;

namespace ApiTests.Context;

/// <summary>Дані сценаріїв бронювання, якими обмінюються кроки.</summary>
public class BookingContext
{
    public string? Token { get; set; }
    public int? BookingId { get; set; }
    public bool Deleted { get; set; }

    /// <summary>Те, що ми надіслали в POST.</summary>
    public Booking? SentBooking { get; set; }

    /// <summary>Яким бронювання ПОВИННО бути на сервері зараз.</summary>
    public Booking? ExpectedBooking { get; set; }
}

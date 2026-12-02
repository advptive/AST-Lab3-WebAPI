using ApiTests.Models;

namespace ApiTests.Context;

//дані, які кроки бронювання передають один одному
public class BookingContext
{
    public string? Token { get; set; }
    public int? BookingId { get; set; }
    public bool Deleted { get; set; }

    //що надіслали в post
    public Booking? SentBooking { get; set; }

    //яким бронювання має бути зараз
    public Booking? ExpectedBooking { get; set; }
}

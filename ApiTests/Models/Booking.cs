using System.Text.Json.Serialization;

namespace ApiTests.Models;

//модель бронювання; jsonpropertyname задає назву поля в json
public record Booking
{
    [JsonPropertyName("firstname")]
    public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("lastname")]
    public string LastName { get; init; } = string.Empty;

    [JsonPropertyName("totalprice")]
    public int TotalPrice { get; init; }

    [JsonPropertyName("depositpaid")]
    public bool DepositPaid { get; init; }

    [JsonPropertyName("bookingdates")]
    public BookingDates BookingDates { get; init; } = new();

    [JsonPropertyName("additionalneeds")]
    public string? AdditionalNeeds { get; init; }
}

public record BookingDates
{
    //дати рядком: рік-місяць-день
    [JsonPropertyName("checkin")]
    public string CheckIn { get; init; } = string.Empty;

    [JsonPropertyName("checkout")]
    public string CheckOut { get; init; } = string.Empty;
}

using System.Text.Json.Serialization;

namespace ApiTests.Models;

/// <summary>
/// Модель бронювання (тіло запитів POST/PUT і відповідей GET/PUT/PATCH).
/// JsonPropertyName потрібен, бо в API поля записані малими літерами без розділювачів
/// (firstname, totalprice), а в C# властивості названі в PascalCase.
/// record дає порівняння за значенням: два бронювання з однаковими полями рівні.
/// </summary>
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
    // Дати зберігаємо рядком у форматі yyyy-MM-dd, як у документації API
    [JsonPropertyName("checkin")]
    public string CheckIn { get; init; } = string.Empty;

    [JsonPropertyName("checkout")]
    public string CheckOut { get; init; } = string.Empty;
}

using ApiTests.Models;

namespace ApiTests.TestData;

/// <summary>Генерує тестові дані бронювань (дати - у майбутньому, формат yyyy-MM-dd).</summary>
public static class BookingFactory
{
    public static Booking Create(string firstName, string lastName, int totalPrice, bool depositPaid) => new()
    {
        FirstName = firstName,
        LastName = lastName,
        TotalPrice = totalPrice,
        DepositPaid = depositPaid,
        BookingDates = new BookingDates
        {
            CheckIn = DateTime.Today.AddDays(30).ToString("yyyy-MM-dd"),
            CheckOut = DateTime.Today.AddDays(35).ToString("yyyy-MM-dd")
        },
        AdditionalNeeds = "Breakfast"
    };

    public static Booking Default() => Create("Denys", "Moroz", 1500, true);

    public static Booking Updated() => new()
    {
        FirstName = "Ivan",
        LastName = "Franko",
        TotalPrice = 2400,
        DepositPaid = false,
        BookingDates = new BookingDates
        {
            CheckIn = DateTime.Today.AddDays(60).ToString("yyyy-MM-dd"),
            CheckOut = DateTime.Today.AddDays(62).ToString("yyyy-MM-dd")
        },
        AdditionalNeeds = "Late checkout"
    };
}

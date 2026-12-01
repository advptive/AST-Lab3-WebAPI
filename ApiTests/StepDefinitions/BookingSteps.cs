using System.Net;
using ApiTests.Clients;
using ApiTests.Config;
using ApiTests.Context;
using ApiTests.Models;
using ApiTests.Support;
using ApiTests.TestData;

namespace ApiTests.StepDefinitions;

/// <summary>
/// Прив'язки (bindings) кроків з Features/Booking.feature до C#-коду.
/// Залежності (клієнт і контексти) Reqnroll передає через конструктор.
/// </summary>
[Binding]
public class BookingSteps
{
    private readonly BookingApiClient _client;
    private readonly ApiContext _api;
    private readonly BookingContext _ctx;

    public BookingSteps(BookingApiClient client, ApiContext api, BookingContext ctx)
    {
        _client = client;
        _api = api;
        _ctx = ctx;
    }

    // ---------------- Given ----------------

    [Given("сервіс бронювань доступний")]
    public async Task GivenBookingServiceIsAvailable()
    {
        var response = await _client.PingAsync();
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, "Restful Booker недоступний (GET /ping)");
    }

    [Given("я авторизований як адміністратор")]
    public async Task GivenIAmAuthorizedAsAdmin()
    {
        var response = await _client.CreateTokenAsync(TestSettings.AdminUsername, TestSettings.AdminPassword);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        var auth = JsonHelper.Deserialize<AuthResponse>(response);
        Assert.IsFalse(string.IsNullOrEmpty(auth.Token), "Токен не отримано");
        _ctx.Token = auth.Token;
    }

    [Given("підготовлено дані бронювання для гостя {string} {string} на суму {int} з депозитом {word}")]
    public void GivenBookingData(string firstName, string lastName, int totalPrice, string depositPaid)
    {
        _ctx.SentBooking = BookingFactory.Create(firstName, lastName, totalPrice, bool.Parse(depositPaid));
    }

    [Given("існує бронювання")]
    public async Task GivenBookingExists()
    {
        var booking = BookingFactory.Default();
        var response = await _client.CreateBookingAsync(booking);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, "Не вдалося створити бронювання для підготовки");

        var created = JsonHelper.Deserialize<CreatedBooking>(response);
        _ctx.BookingId = created.BookingId;
        _ctx.ExpectedBooking = booking;
    }

    // ---------------- When (одна дія на сценарій) ----------------

    [When("я авторизуюся з логіном {string} та паролем {string}")]
    public async Task WhenIAuthorize(string username, string password)
    {
        _api.LastResponse = await _client.CreateTokenAsync(username, password);
    }

    [When("я створюю бронювання")]
    public async Task WhenICreateBooking()
    {
        _api.LastResponse = await _client.CreateBookingAsync(_ctx.SentBooking!);

        if (_api.LastResponse.StatusCode == HttpStatusCode.OK)
            _ctx.BookingId = JsonHelper.Deserialize<CreatedBooking>(_api.LastResponse).BookingId;
    }

    [When("я запитую список усіх бронювань")]
    public async Task WhenIRequestAllBookings()
    {
        _api.LastResponse = await _client.GetBookingIdsAsync();
    }

    [When("я запитую це бронювання")]
    public async Task WhenIRequestThisBooking()
    {
        _api.LastResponse = await _client.GetBookingAsync(_ctx.BookingId!.Value);
    }

    [When("я запитую бронювання з ідентифікатором {int}")]
    public async Task WhenIRequestBookingById(int id)
    {
        _api.LastResponse = await _client.GetBookingAsync(id);
    }

    [When("я повністю оновлюю бронювання новими даними")]
    public async Task WhenIFullyUpdateBooking()
    {
        var updated = BookingFactory.Updated();
        _api.LastResponse = await _client.UpdateBookingAsync(_ctx.BookingId!.Value, updated, _ctx.Token);
        _ctx.ExpectedBooking = updated; // після PUT бронювання має повністю замінитися
    }

    [When("я повністю оновлюю бронювання новими даними без авторизації")]
    public async Task WhenIFullyUpdateBookingWithoutToken()
    {
        // ExpectedBooking НЕ змінюємо: без токена сервер не повинен нічого змінити
        _api.LastResponse = await _client.UpdateBookingAsync(_ctx.BookingId!.Value, BookingFactory.Updated(), token: null);
    }

    [When("я змінюю лише прізвище гостя на {string}")]
    public async Task WhenIChangeOnlyLastName(string newLastName)
    {
        var fields = new Dictionary<string, object> { ["lastname"] = newLastName };
        _api.LastResponse = await _client.PartialUpdateBookingAsync(_ctx.BookingId!.Value, fields, _ctx.Token);
        // with-вираз: копія очікуваного бронювання, де змінено тільки прізвище
        _ctx.ExpectedBooking = _ctx.ExpectedBooking! with { LastName = newLastName };
    }

    [When("я видаляю бронювання")]
    public async Task WhenIDeleteBooking()
    {
        _api.LastResponse = await _client.DeleteBookingAsync(_ctx.BookingId!.Value, _ctx.Token);
        _ctx.Deleted = _api.LastResponse.StatusCode == HttpStatusCode.Created;
    }

    [When("я видаляю бронювання без авторизації")]
    public async Task WhenIDeleteBookingWithoutToken()
    {
        _api.LastResponse = await _client.DeleteBookingAsync(_ctx.BookingId!.Value, token: null);
    }

    // ---------------- Then ----------------

    [Then("відповідь містить токен авторизації")]
    public void ThenResponseContainsToken()
    {
        var auth = JsonHelper.Deserialize<AuthResponse>(_api.LastResponse!);
        Assert.IsFalse(string.IsNullOrWhiteSpace(auth.Token), "У відповіді немає токена");
    }

    [Then("відповідь містить причину відмови {string}")]
    public void ThenResponseContainsReason(string expectedReason)
    {
        var auth = JsonHelper.Deserialize<AuthResponse>(_api.LastResponse!);
        Assert.AreEqual(expectedReason, auth.Reason);
        Assert.IsNull(auth.Token, "При невірному паролі токен видаватися не повинен");
    }

    [Then("відповідь містить ідентифікатор нового бронювання")]
    public void ThenResponseContainsNewBookingId()
    {
        var created = JsonHelper.Deserialize<CreatedBooking>(_api.LastResponse!);
        Assert.IsTrue(created.BookingId > 0, "bookingid має бути додатним числом");
    }

    [Then("створене бронювання містить надіслані дані")]
    public void ThenCreatedBookingContainsSentData()
    {
        var created = JsonHelper.Deserialize<CreatedBooking>(_api.LastResponse!);
        Assert.AreEqual(_ctx.SentBooking, created.Booking); // порівняння record за значенням
    }

    [Then("список бронювань не порожній")]
    public void ThenBookingListIsNotEmpty()
    {
        var ids = JsonHelper.Deserialize<List<BookingIdItem>>(_api.LastResponse!);
        Assert.IsTrue(ids.Count > 0, "Список бронювань порожній");
    }

    [Then("бронювання у відповіді збігається з очікуваним")]
    public void ThenBookingInResponseMatchesExpected()
    {
        var actual = JsonHelper.Deserialize<Booking>(_api.LastResponse!);
        Assert.AreEqual(_ctx.ExpectedBooking, actual);
    }

    [Then("бронювання більше не існує")]
    public async Task ThenBookingNoLongerExists()
    {
        var response = await _client.GetBookingAsync(_ctx.BookingId!.Value);
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode, "Бронювання досі існує після DELETE");
    }

    [Then("бронювання не змінилося")]
    public async Task ThenBookingIsUnchanged()
    {
        var response = await _client.GetBookingAsync(_ctx.BookingId!.Value);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual(_ctx.ExpectedBooking, JsonHelper.Deserialize<Booking>(response));
    }
}

using ApiTests.Models;
using RestSharp;

namespace ApiTests.Clients;

/// <summary>
/// Обгортка над RestClient для Restful Booker API.
/// Кожен метод = один endpoint з документації. Метод лише надсилає запит
/// і повертає RestResponse; перевірки (Assert) робляться в Then-кроках.
/// </summary>
public class BookingApiClient : IDisposable
{
    private readonly RestClient _client;
    private readonly string _host;

    public BookingApiClient(string baseUrl)
    {
        _client = new RestClient(new RestClientOptions(baseUrl));
        _host = new Uri(baseUrl).Host;
    }

    // GET /ping – HealthCheck, при успіху повертає 201 Created
    public Task<RestResponse> PingAsync() =>
        _client.ExecuteAsync(new RestRequest("ping", Method.Get));

    // POST /auth – створення токена
    public Task<RestResponse> CreateTokenAsync(string username, string password)
    {
        var request = new RestRequest("auth", Method.Post);
        request.AddJsonBody(new AuthRequest { Username = username, Password = password });
        return _client.ExecuteAsync(request);
    }

    // GET /booking – список ідентифікаторів усіх бронювань
    public Task<RestResponse> GetBookingIdsAsync()
    {
        var request = new RestRequest("booking", Method.Get);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    // GET /booking/{id} – одне бронювання
    public Task<RestResponse> GetBookingAsync(int id)
    {
        var request = new RestRequest("booking/{id}", Method.Get);
        request.AddUrlSegment("id", id);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    // POST /booking – створення (токен НЕ потрібен)
    public Task<RestResponse> CreateBookingAsync(Booking booking)
    {
        var request = new RestRequest("booking", Method.Post);
        request.AddHeader("Accept", "application/json");
        request.AddJsonBody(booking); // серіалізація об'єкта в JSON + Content-Type: application/json
        return _client.ExecuteAsync(request);
    }

    // PUT /booking/{id} – повне оновлення (потрібен токен)
    public Task<RestResponse> UpdateBookingAsync(int id, Booking booking, string? token)
    {
        var request = new RestRequest("booking/{id}", Method.Put);
        request.AddUrlSegment("id", id);
        request.AddHeader("Accept", "application/json");
        AddToken(request, token);
        request.AddJsonBody(booking);
        return _client.ExecuteAsync(request);
    }

    // PATCH /booking/{id} – часткове оновлення (потрібен токен)
    public Task<RestResponse> PartialUpdateBookingAsync(int id, IDictionary<string, object> fields, string? token)
    {
        var request = new RestRequest("booking/{id}", Method.Patch);
        request.AddUrlSegment("id", id);
        request.AddHeader("Accept", "application/json");
        AddToken(request, token);
        request.AddJsonBody(fields); // надсилаємо ЛИШЕ поля, які змінюємо
        return _client.ExecuteAsync(request);
    }

    // DELETE /booking/{id} – видалення (потрібен токен), без тіла
    public Task<RestResponse> DeleteBookingAsync(int id, string? token)
    {
        var request = new RestRequest("booking/{id}", Method.Delete);
        request.AddUrlSegment("id", id);
        AddToken(request, token);
        return _client.ExecuteAsync(request);
    }

    /// <summary>
    /// Токен передається в заголовку запиту через cookie: "Cookie: token=abc123"
    /// (так вимагає документація для PUT, PATCH і DELETE).
    /// </summary>
    private void AddToken(RestRequest request, string? token)
    {
        if (!string.IsNullOrEmpty(token))
            request.AddCookie("token", token, "/", _host);
    }

    public void Dispose() => _client.Dispose();
}

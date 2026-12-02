using ApiTests.Models;
using RestSharp;

namespace ApiTests.Clients;

//клієнт для restful booker: один метод = один endpoint, перевірок тут немає
public class BookingApiClient : IDisposable
{
    private readonly RestClient _client;
    private readonly string _host;

    public BookingApiClient(string baseUrl)
    {
        _client = new RestClient(new RestClientOptions(baseUrl));
        _host = new Uri(baseUrl).Host;
    }

    //get /ping: перевірка, що сервер живий (201)
    public Task<RestResponse> PingAsync() =>
        _client.ExecuteAsync(new RestRequest("ping", Method.Get));

    //post /auth: отримати токен
    public Task<RestResponse> CreateTokenAsync(string username, string password)
    {
        var request = new RestRequest("auth", Method.Post);
        request.AddJsonBody(new AuthRequest { Username = username, Password = password });
        return _client.ExecuteAsync(request);
    }

    //get /booking: список id усіх бронювань
    public Task<RestResponse> GetBookingIdsAsync()
    {
        var request = new RestRequest("booking", Method.Get);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    //get /booking/{id}: одне бронювання
    public Task<RestResponse> GetBookingAsync(int id)
    {
        var request = new RestRequest("booking/{id}", Method.Get);
        request.AddUrlSegment("id", id);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    //post /booking: створити (без токена)
    public Task<RestResponse> CreateBookingAsync(Booking booking)
    {
        var request = new RestRequest("booking", Method.Post);
        request.AddHeader("Accept", "application/json");
        request.AddJsonBody(booking); //об'єкт -> json
        return _client.ExecuteAsync(request);
    }

    //put /booking/{id}: повне оновлення (з токеном)
    public Task<RestResponse> UpdateBookingAsync(int id, Booking booking, string? token)
    {
        var request = new RestRequest("booking/{id}", Method.Put);
        request.AddUrlSegment("id", id);
        request.AddHeader("Accept", "application/json");
        AddToken(request, token);
        request.AddJsonBody(booking);
        return _client.ExecuteAsync(request);
    }

    //patch /booking/{id}: часткове оновлення (з токеном)
    public Task<RestResponse> PartialUpdateBookingAsync(int id, IDictionary<string, object> fields, string? token)
    {
        var request = new RestRequest("booking/{id}", Method.Patch);
        request.AddUrlSegment("id", id);
        request.AddHeader("Accept", "application/json");
        AddToken(request, token);
        request.AddJsonBody(fields); //тільки змінені поля
        return _client.ExecuteAsync(request);
    }

    //delete /booking/{id}: видалити (з токеном), тіла немає
    public Task<RestResponse> DeleteBookingAsync(int id, string? token)
    {
        var request = new RestRequest("booking/{id}", Method.Delete);
        request.AddUrlSegment("id", id);
        AddToken(request, token);
        return _client.ExecuteAsync(request);
    }

    //токен іде в заголовку cookie
    private void AddToken(RestRequest request, string? token)
    {
        if (!string.IsNullOrEmpty(token))
            request.AddCookie("token", token, "/", _host);
    }

    public void Dispose() => _client.Dispose();
}

using RestSharp;

namespace ApiTests.Clients;

/// <summary>
/// Обгортка над RestClient для PokeAPI (https://pokeapi.co).
/// API лише для читання: підтримує тільки GET, авторизація не потрібна.
/// </summary>
public class PokeApiClient : IDisposable
{
    private readonly RestClient _client;

    public PokeApiClient(string baseUrl)
    {
        _client = new RestClient(new RestClientOptions(baseUrl));
    }

    // GET /pokemon/{name або id}
    public Task<RestResponse> GetPokemonAsync(string nameOrId)
    {
        var request = new RestRequest("pokemon/{nameOrId}", Method.Get);
        request.AddUrlSegment("nameOrId", nameOrId);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    // GET /pokemon?limit=N&offset=M – посторінковий список
    public Task<RestResponse> GetPokemonPageAsync(int limit, int offset = 0)
    {
        var request = new RestRequest("pokemon", Method.Get);
        request.AddQueryParameter("limit", limit);
        request.AddQueryParameter("offset", offset);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    // GET /type/{name}
    public Task<RestResponse> GetTypeAsync(string typeName)
    {
        var request = new RestRequest("type/{name}", Method.Get);
        request.AddUrlSegment("name", typeName);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    public void Dispose() => _client.Dispose();
}

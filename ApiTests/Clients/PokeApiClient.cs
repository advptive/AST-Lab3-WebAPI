using RestSharp;

namespace ApiTests.Clients;

//клієнт для pokeapi: тільки get, без авторизації
public class PokeApiClient : IDisposable
{
    private readonly RestClient _client;

    public PokeApiClient(string baseUrl)
    {
        _client = new RestClient(new RestClientOptions(baseUrl));
    }

    //get /pokemon/{name або id}
    public Task<RestResponse> GetPokemonAsync(string nameOrId)
    {
        var request = new RestRequest("pokemon/{nameOrId}", Method.Get);
        request.AddUrlSegment("nameOrId", nameOrId);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    //get /pokemon?limit=&offset=: список посторінково
    public Task<RestResponse> GetPokemonPageAsync(int limit, int offset = 0)
    {
        var request = new RestRequest("pokemon", Method.Get);
        request.AddQueryParameter("limit", limit);
        request.AddQueryParameter("offset", offset);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    //get /type/{name}
    public Task<RestResponse> GetTypeAsync(string typeName)
    {
        var request = new RestRequest("type/{name}", Method.Get);
        request.AddUrlSegment("name", typeName);
        request.AddHeader("Accept", "application/json");
        return _client.ExecuteAsync(request);
    }

    public void Dispose() => _client.Dispose();
}

using ApiTests.Clients;
using ApiTests.Context;
using ApiTests.Models;
using ApiTests.Support;

namespace ApiTests.StepDefinitions;

/// <summary>Прив'язки кроків з Features/Pokemon.feature.</summary>
[Binding]
public class PokemonSteps
{
    private readonly PokeApiClient _client;
    private readonly ApiContext _api;

    public PokemonSteps(PokeApiClient client, ApiContext api)
    {
        _client = client;
        _api = api;
    }

    [When("я запитую покемона {string}")]
    public async Task WhenIRequestPokemonByName(string name)
    {
        _api.LastResponse = await _client.GetPokemonAsync(name);
    }

    [When("я запитую покемона з ідентифікатором {int}")]
    public async Task WhenIRequestPokemonById(int id)
    {
        _api.LastResponse = await _client.GetPokemonAsync(id.ToString());
    }

    [When("я запитую список покемонів з лімітом {int}")]
    public async Task WhenIRequestPokemonPage(int limit)
    {
        _api.LastResponse = await _client.GetPokemonPageAsync(limit);
    }

    [When("я запитую тип покемонів {string}")]
    public async Task WhenIRequestType(string typeName)
    {
        _api.LastResponse = await _client.GetTypeAsync(typeName);
    }

    [Then("ідентифікатор покемона {int}")]
    public void ThenPokemonIdIs(int expectedId)
    {
        var pokemon = JsonHelper.Deserialize<Pokemon>(_api.LastResponse!);
        Assert.AreEqual(expectedId, pokemon.Id);
    }

    [Then("назва покемона {string}")]
    public void ThenPokemonNameIs(string expectedName)
    {
        var pokemon = JsonHelper.Deserialize<Pokemon>(_api.LastResponse!);
        Assert.AreEqual(expectedName, pokemon.Name);
    }

    [Then("покемон має тип {string}")]
    public void ThenPokemonHasType(string expectedType)
    {
        var pokemon = JsonHelper.Deserialize<Pokemon>(_api.LastResponse!);
        var types = pokemon.Types.Select(t => t.Type.Name).ToList();
        CollectionAssert.Contains(types, expectedType);
    }

    [Then("у відповіді {int} покемонів")]
    public void ThenPageContainsCount(int expectedCount)
    {
        var page = JsonHelper.Deserialize<PokemonPage>(_api.LastResponse!);
        Assert.AreEqual(expectedCount, page.Results.Count);
    }

    [Then("загальна кількість покемонів більша за {int}")]
    public void ThenTotalCountGreaterThan(int min)
    {
        var page = JsonHelper.Deserialize<PokemonPage>(_api.LastResponse!);
        Assert.IsTrue(page.Count > min, $"count = {page.Count}");
    }

    [Then("до цього типу належить покемон {string}")]
    public void ThenTypeContainsPokemon(string pokemonName)
    {
        var type = JsonHelper.Deserialize<PokemonTypeInfo>(_api.LastResponse!);
        var names = type.Pokemon.Select(p => p.Pokemon.Name).ToList();
        CollectionAssert.Contains(names, pokemonName);
    }
}

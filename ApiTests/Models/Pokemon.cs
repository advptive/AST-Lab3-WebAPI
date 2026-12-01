using System.Text.Json.Serialization;

namespace ApiTests.Models;

/// <summary>Посилання на ресурс PokeAPI: { "name": "...", "url": "..." }</summary>
public class NamedResource
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

/// <summary>Відповідь GET /pokemon/{name або id} (лише потрібні нам поля)</summary>
public class Pokemon
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("types")]
    public List<PokemonTypeSlot> Types { get; set; } = new();
}

public class PokemonTypeSlot
{
    [JsonPropertyName("slot")]
    public int Slot { get; set; }

    [JsonPropertyName("type")]
    public NamedResource Type { get; set; } = new();
}

/// <summary>Відповідь GET /pokemon?limit=N&amp;offset=M (посторінковий список)</summary>
public class PokemonPage
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("results")]
    public List<NamedResource> Results { get; set; } = new();
}

/// <summary>Відповідь GET /type/{name}</summary>
public class PokemonTypeInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("pokemon")]
    public List<TypePokemonEntry> Pokemon { get; set; } = new();
}

public class TypePokemonEntry
{
    [JsonPropertyName("pokemon")]
    public NamedResource Pokemon { get; set; } = new();
}

using System.Text.Json.Serialization;

namespace ApiTests.Models;

//посилання на ресурс: name + url
public class NamedResource
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

//покемон (тільки потрібні поля)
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

//сторінка списку покемонів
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

//тип покемонів і список покемонів цього типу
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

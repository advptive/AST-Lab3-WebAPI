namespace ApiTests.Config;

/// <summary>
/// Налаштування тестів: адреси API та облікові дані адміністратора.
/// Облікові дані взяті з документації Restful Booker (розділ Auth - CreateToken).
/// </summary>
public static class TestSettings
{
    public const string BookingBaseUrl = "https://restful-booker.herokuapp.com";
    public const string AdminUsername = "admin";
    public const string AdminPassword = "password123";

    public const string PokeApiBaseUrl = "https://pokeapi.co/api/v2";
}

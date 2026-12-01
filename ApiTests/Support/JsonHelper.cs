using System.Text.Json;
using RestSharp;

namespace ApiTests.Support;

/// <summary>
/// Десеріалізація: перетворення JSON-рядка з тіла відповіді в C#-об'єкт.
/// (Серіалізація - зворотне: об'єкт -> JSON, її робить AddJsonBody.)
/// </summary>
public static class JsonHelper
{
    public static T Deserialize<T>(RestResponse response)
    {
        Assert.IsFalse(string.IsNullOrWhiteSpace(response.Content), "Тіло відповіді порожнє");
        var result = JsonSerializer.Deserialize<T>(response.Content!);
        Assert.IsNotNull(result, $"Не вдалося перетворити відповідь у {typeof(T).Name}: {response.Content}");
        return result!;
    }
}

using System.Text.Json;
using RestSharp;

namespace ApiTests.Support;

//десеріалізація: json з відповіді -> об'єкт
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

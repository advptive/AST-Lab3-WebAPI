using ApiTests.Context;

namespace ApiTests.StepDefinitions;

/// <summary>
/// Спільні кроки для обох feature-файлів. Перевірка статус-коду -
/// ПЕРША перевірка будь-якого запиту, тому вона в одному методі для всіх.
/// </summary>
[Binding]
public class CommonSteps
{
    private readonly ApiContext _api;

    public CommonSteps(ApiContext api) => _api = api;

    [Then("статус відповіді {int}")]
    public void ThenResponseStatusIs(int expectedStatus)
    {
        Assert.IsNotNull(_api.LastResponse, "Запит не було виконано");
        Assert.AreEqual(expectedStatus, (int)_api.LastResponse.StatusCode,
            $"Неочікуваний статус-код. Тіло відповіді: {_api.LastResponse.Content}");
    }
}

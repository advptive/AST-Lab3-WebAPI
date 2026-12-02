using ApiTests.Context;

namespace ApiTests.StepDefinitions;

//спільний крок для обох api: перевірка статус-коду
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

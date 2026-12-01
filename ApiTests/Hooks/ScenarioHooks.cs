using ApiTests.Clients;
using ApiTests.Config;
using ApiTests.Context;
using Reqnroll.BoDi;

namespace ApiTests.Hooks;

/// <summary>
/// Хуки - методи, які Reqnroll викликає на певних етапах виконання.
/// BeforeScenario: створюємо (завантажуємо) HTTP-клієнт і кладемо в DI-контейнер.
/// AfterScenario: прибираємо тестові дані та звільняємо клієнт з пам'яті.
/// Тег у дужках означає, що хук спрацьовує лише для сценаріїв з цим тегом.
/// </summary>
[Binding]
public class ScenarioHooks
{
    private readonly IObjectContainer _container;

    public ScenarioHooks(IObjectContainer container) => _container = container;

    [BeforeScenario("booking")]
    public void CreateBookingClient() =>
        _container.RegisterInstanceAs(new BookingApiClient(TestSettings.BookingBaseUrl));

    [BeforeScenario("pokeapi")]
    public void CreatePokeApiClient() =>
        _container.RegisterInstanceAs(new PokeApiClient(TestSettings.PokeApiBaseUrl));

    [AfterScenario("booking")]
    public async Task CleanUpBooking()
    {
        var client = _container.Resolve<BookingApiClient>();
        var ctx = _container.Resolve<BookingContext>();

        // Якщо сценарій створив бронювання і не видалив його - видаляємо,
        // щоб не залишати "сміття" на сервері.
        if (ctx.BookingId is int id && !ctx.Deleted)
        {
            var token = ctx.Token;
            if (token is null)
            {
                var auth = await client.CreateTokenAsync(TestSettings.AdminUsername, TestSettings.AdminPassword);
                token = System.Text.Json.JsonDocument.Parse(auth.Content!).RootElement
                    .GetProperty("token").GetString();
            }
            await client.DeleteBookingAsync(id, token);
        }

        client.Dispose();
    }

    [AfterScenario("pokeapi")]
    public void DisposePokeApiClient() =>
        _container.Resolve<PokeApiClient>().Dispose();
}

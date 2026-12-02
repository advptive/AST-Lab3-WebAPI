using ApiTests.Clients;
using ApiTests.Config;
using ApiTests.Context;
using Reqnroll.BoDi;

namespace ApiTests.Hooks;

//хуки: до сценарію створюємо клієнт, після - прибираємо дані і звільняємо пам'ять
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

        //видаляємо бронювання, яке тест створив, але не видалив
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

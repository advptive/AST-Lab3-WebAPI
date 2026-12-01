using RestSharp;

namespace ApiTests.Context;

/// <summary>
/// Спільний стан сценарію: остання відповідь сервера.
/// When-крок кладе сюди відповідь, Then-кроки її перевіряють.
/// Reqnroll створює один екземпляр на сценарій (context injection).
/// </summary>
public class ApiContext
{
    public RestResponse? LastResponse { get; set; }
}

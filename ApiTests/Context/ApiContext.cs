using RestSharp;

namespace ApiTests.Context;

//остання відповідь сервера: when кладе, then перевіряє
public class ApiContext
{
    public RestResponse? LastResponse { get; set; }
}

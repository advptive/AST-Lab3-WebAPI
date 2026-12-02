using System.Text.Json.Serialization;

namespace ApiTests.Models;

//тіло запиту post /auth
public class AuthRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

//відповідь post /auth: token або reason при невірному паролі
public class AuthResponse
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}

using System.Text.Json.Serialization;

namespace ApiTests.Models;

/// <summary>Тіло запиту POST /auth</summary>
public class AuthRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Відповідь POST /auth. Успіх: { "token": "abc123" }.
/// Невірні дані: { "reason": "Bad credentials" } (статус при цьому теж 200!).
/// </summary>
public class AuthResponse
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}

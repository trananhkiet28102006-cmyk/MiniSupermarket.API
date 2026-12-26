using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms;

public static class SessionManager
{
    public static HttpClient Client { get; } = new() { BaseAddress = new Uri("https://localhost:7123/api/") };
    public static string JwtToken { get; set; } = string.Empty;
    public static string CurrentUsername { get; set; } = string.Empty;
    public static string CurrentFullName { get; set; } = string.Empty;
    public static string CurrentRole { get; set; } = string.Empty;

    public static void SignIn(string token, string role, string username = "", string fullName = "")
    {
        JwtToken = token;
        CurrentRole = role;
        CurrentUsername = username;
        CurrentFullName = fullName;
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public static void SignOut()
    {
        JwtToken = string.Empty;
        CurrentUsername = string.Empty;
        CurrentFullName = string.Empty;
        CurrentRole = string.Empty;
        Client.DefaultRequestHeaders.Authorization = null;
    }
}

public static class ApiClientService
{
    public static HttpClient Client => SessionManager.Client;
}

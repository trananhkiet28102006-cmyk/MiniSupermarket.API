using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms;

public static class SessionManager
{
    public static HttpClient Client { get; } = new() { BaseAddress = new Uri("https://localhost:7123/api/") };
    public static string CurrentRole { get; private set; } = "";

    public static void SignIn(string token, string role)
    {
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        CurrentRole = role;
    }
}

namespace AqaCSharpPet.Tests.Helpers;

public class ApiClientFactory
{
    public static HttpClient Create()
    {
        return new HttpClient
        {
            BaseAddress = new Uri("https://fakerestapi.azurewebsites.net/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }
}
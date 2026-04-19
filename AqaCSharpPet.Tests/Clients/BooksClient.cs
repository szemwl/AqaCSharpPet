using System.Text.Json;
using AqaCSharpPet.Tests.Models;

namespace AqaCSharpPet.Tests.Clients;

public class BooksClient
{
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public BooksClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        using var response = await _httpClient.GetAsync("api/v1/Books");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Book>>(json, _jsonOptions) ?? new List<Book>();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/v1/Books/{id}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStreamAsync();
        return JsonSerializer.Deserialize<Book>(json, _jsonOptions);
    }
}
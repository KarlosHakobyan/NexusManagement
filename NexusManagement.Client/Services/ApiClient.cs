using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace NexusManagement.Client.Services;

public sealed class ApiClient(HttpClient http, AuthState auth)
{
    public async Task<T?> GetAsync<T>(string url)
    {
        using var request = await CreateRequestAsync(HttpMethod.Get, url);
        using var response = await http.SendAsync(request);

        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string url,
        TRequest body)
    {
        using var request = await CreateRequestAsync(HttpMethod.Post, url);
        request.Content = JsonContent.Create(body);

        using var response = await http.SendAsync(request);

        await EnsureSuccessAsync(response);

        if (response.StatusCode == HttpStatusCode.NoContent)
            return default;

        return await response.Content.ReadFromJsonAsync<TResponse>();
    }

    public async Task<TResponse?> PatchAsync<TRequest, TResponse>(
        string url,
        TRequest body)
    {
        using var request = await CreateRequestAsync(HttpMethod.Patch, url);
        request.Content = JsonContent.Create(body);

        using var response = await http.SendAsync(request);

        await EnsureSuccessAsync(response);

        if (response.StatusCode == HttpStatusCode.NoContent ||
            response.Content.Headers.ContentLength == 0)
            return default;

        return await response.Content.ReadFromJsonAsync<TResponse>();
    }

    public async Task<TResponse?> PutAsync<TRequest, TResponse>(
        string url,
        TRequest body)
    {
        using var request = await CreateRequestAsync(HttpMethod.Put, url);
        request.Content = JsonContent.Create(body);

        using var response = await http.SendAsync(request);

        await EnsureSuccessAsync(response);

        if (response.StatusCode == HttpStatusCode.NoContent ||
            response.Content.Headers.ContentLength == 0)
            return default;

        return await response.Content.ReadFromJsonAsync<TResponse>();
    }

    public async Task PutNoContentAsync<TRequest>(
        string url,
        TRequest body)
    {
        using var request = await CreateRequestAsync(HttpMethod.Put, url);
        request.Content = JsonContent.Create(body);

        using var response = await http.SendAsync(request);

        await EnsureSuccessAsync(response);
    }

    public async Task DeleteAsync(string url)
    {
        using var request = await CreateRequestAsync(HttpMethod.Delete, url);
        using var response = await http.SendAsync(request);

        await EnsureSuccessAsync(response);
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        HttpMethod method,
        string url)
    {
        var request = new HttpRequestMessage(method, url);
        var token = await auth.GetTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();

        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(body)
                ? $"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}"
                : body,
            null,
            response.StatusCode);
    }
}
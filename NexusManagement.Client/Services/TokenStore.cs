using Microsoft.JSInterop;

namespace NexusManagement.Client.Services;

public class TokenStore(IJSRuntime js)
{
    private const string Key = "nexus_token";
    public ValueTask SetAsync(string token) => js.InvokeVoidAsync("localStorage.setItem", Key, token);
    public ValueTask<string?> GetAsync() => js.InvokeAsync<string?>("localStorage.getItem", Key);
    public ValueTask ClearAsync() => js.InvokeVoidAsync("localStorage.removeItem", Key);
}

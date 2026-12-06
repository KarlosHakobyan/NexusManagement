namespace NexusManagement.Client.Services;

public sealed class AuthState(
    TokenStore store,
    JwtAuthenticationStateProvider authenticationProvider)
{
    public Task<string?> GetTokenAsync() =>
        store.GetAsync().AsTask();

    public async Task SetTokenAsync(string token)
    {
        await store.SetAsync(token);
        authenticationProvider.NotifyUserAuthenticationChanged();
    }

    public async Task LogoutAsync()
    {
        await store.ClearAsync();
        authenticationProvider.NotifyUserAuthenticationChanged();
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var state = await authenticationProvider.GetAuthenticationStateAsync();

        return state.User.Identity?.IsAuthenticated == true;
    }
}
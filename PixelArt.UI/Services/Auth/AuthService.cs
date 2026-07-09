using PixelArt.Blazor.Authentication;
using PixelArt.Core.DTO.Auth;
using System.Net.Http.Json;

namespace PixelArt.UI.Services.Auth
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiAuthenticationStateProvider _authenticationStateProvider;

        public AuthService(
            HttpClient httpClient,
            ApiAuthenticationStateProvider authenticationStateProvider)
        {
            _httpClient = httpClient;
            _authenticationStateProvider = authenticationStateProvider;
        }

        // LOGIN
        public async Task<bool> LoginAsync(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/login", request);

            if (!response.IsSuccessStatusCode)
                return false;

            var login = await response.Content.ReadFromJsonAsync<LoginResponse>();

            if (login is null)
                return false;

            await _authenticationStateProvider.MarkUserAsAuthenticated(login.Token);

            return true;
        }

        // REGISTER
        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/register", dto);

            return response.IsSuccessStatusCode;
        }

        // LOGOUT
        public async Task LogoutAsync()
        {
            await _authenticationStateProvider.MarkUserAsLoggedOut();
        }
    }
}
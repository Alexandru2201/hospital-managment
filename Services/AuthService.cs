using hospital_managment.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;

namespace hospital_managment.Services
{
    /// <summary>
    /// Handles login/logout and exposes the current user's JWT claims.
    /// </summary>
    public class AuthService
    {
        private const string TokenKey = "jwt_token";
        private readonly HttpClient _http;
        private string? _cachedToken;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        // ?? Current-session properties ?????????????????????????????????????????

        public string? Token => _cachedToken ?? SecureStorage.Default.GetAsync(TokenKey).GetAwaiter().GetResult();

        public string? CurrentEmail { get; private set; }
        public string? CurrentRole  { get; private set; }

        public bool IsLoggedIn => !string.IsNullOrEmpty(Token) && !IsTokenExpired(Token);

        // ?? Auth operations ????????????????????????????????????????????????????

        /// <summary>POST /api/Auth/login and persist the JWT.</summary>
        public async Task<(bool Success, string? Error)> LoginAsync(string email, string password)
        {
            try
            {
                // Mock login for local database testing
                if (email == "admin@hospital.com" && password == "admin123")
                {
                    var token = "mock_jwt_token_admin";
                    await PersistTokenAsync(token);
                    CurrentEmail = email;
                    CurrentRole = "Admin";
                    return (true, null);
                }
                else if (email == "patient@hospital.com" && password == "patient123")
                {
                    var token = "mock_jwt_token_patient";
                    await PersistTokenAsync(token);
                    CurrentEmail = email;
                    CurrentRole = "Patient";
                    return (true, null);
                }
                else
                {
                    return (false, "Invalid credentials.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }

        public async Task LogoutAsync()
        {
            _cachedToken = null;
            CurrentEmail = null;
            CurrentRole  = null;
            SecureStorage.Default.Remove(TokenKey);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Called on app startup to restore session from secure storage.
        /// </summary>
        public async Task TryRestoreSessionAsync()
        {
            var token = await SecureStorage.Default.GetAsync(TokenKey);
            if (!string.IsNullOrEmpty(token) && !IsTokenExpired(token))
            {
                _cachedToken = token;
                ReadClaims(token);
            }
            else
            {
                await LogoutAsync();
            }
        }

        // ?? Helpers ????????????????????????????????????????????????????????????

        private async Task PersistTokenAsync(string token)
        {
            _cachedToken = token;
            await SecureStorage.Default.SetAsync(TokenKey, token);
        }

        private void ReadClaims(string token)
        {
            if (token == "mock_jwt_token_admin")
            {
                CurrentEmail = "admin@hospital.com";
                CurrentRole = "Admin";
                return;
            }
            else if (token == "mock_jwt_token_patient")
            {
                CurrentEmail = "patient@hospital.com";
                CurrentRole = "Patient";
                return;
            }

            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token)) return;
            var jwt = handler.ReadJwtToken(token);
            CurrentEmail = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
            CurrentRole  = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Role  || c.Type == "role")?.Value;
        }

        private static bool IsTokenExpired(string token)
        {
            if (token == "mock_jwt_token_admin" || token == "mock_jwt_token_patient")
            {
                return false;
            }

            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(token)) return true;
                var jwt = handler.ReadJwtToken(token);
                return jwt.ValidTo < DateTime.UtcNow;
            }
            catch { return true; }
        }
    }
}

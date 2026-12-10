using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CleanSyncPro.Frontend.Models.IdentityAccessManagement;

namespace CleanSyncPro.Frontend.Services.IdentityAccessManagement
{
    /// <summary>
    /// Professional IAM API service that automatically injects JWT tokens
    /// from Session (JwtToken, PendingLoginToken, or NewUserToken) into
    /// every outgoing request to secure backend endpoints.
    /// </summary>
    public class IamApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _ctx;
        private readonly ILogger<IamApiService> _logger;
        private readonly string _baseUrl;

        public IamApiService(HttpClient httpClient,
                             IConfiguration configuration,
                             IHttpContextAccessor contextAccessor,
                             ILogger<IamApiService> logger)
        {
            _httpClient = httpClient;
            _ctx = contextAccessor;
            _logger = logger;
            _baseUrl = configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287";
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /* ═══════════════════════════════════════════════════════════════
           PUBLIC API METHODS (using proper DTOs from Models)
           ═══════════════════════════════════════════════════════════════ */

        // ───────────── AUTHENTICATION ─────────────
        public async Task<(bool Success, TokenResponse? Data, string Error)> LoginAsync(object data)
            => await CallWithData<TokenResponse>("api/identity/login", data);

        public async Task<(bool Success, TokenResponse? Data, string Error)> RegisterAsync(object data)
            => await CallWithData<TokenResponse>("api/identity/register", data);

        public async Task<(bool Success, string Error)> LogoutAsync()
            => await CallNoContent("api/identity/logout", null);

        // ───────────── MFA & OTP ─────────────
        public async Task<(bool Success, OtpResponse? Data, string Error)> SendOtpAsync(object data)
            => await CallWithData<OtpResponse>("api/identity/send-otp", data);

        public async Task<(bool Success, TokenResponse? Data, string Error)> VerifyOtpAsync(object data)
            => await CallWithData<TokenResponse>("api/identity/verify-otp", data);

        // ───────────── TOTP FUNCTIONALITY ─────────────
        public async Task<(bool Success, SetupTotpResponse? Data, string Error)> SetupTotpAsync(object data)
            => await CallWithData<SetupTotpResponse>("api/identity/setup-totp", data);

        public async Task<(bool Success, string Error)> EnableTotpAsync(object data)
            => await CallNoContent("api/identity/enable-totp", data);

        public async Task<(bool Success, TokenResponse? Data, string Error)> VerifyTotpAsync(object data)
            => await CallWithData<TokenResponse>("api/identity/verify-totp", data);

        public async Task<(bool Success, TotpStatusResponse? Data, string Error)> GetTotpStatusAsync()
            => await CallGetData<TotpStatusResponse>("api/identity/totp-status");

        public async Task<(bool Success, string Error)> DisableTotpAsync(object data)
            => await CallNoContent("api/identity/disable-totp", data);

        // ───────────── BACKUP CODES ─────────────
        public async Task<(bool Success, BackupCodeResponse? Data, string Error)> GenerateBackupCodesAsync()
            => await CallWithData<BackupCodeResponse>("api/identity/generate-backup-codes", null);

        public async Task<(bool Success, TokenResponse? Data, string Error)> LoginWithBackupCodeAsync(object data)
            => await CallWithData<TokenResponse>("api/identity/login-backup-code", data);

        // ───────────── DEVICE TRUST ─────────────
        public async Task<(bool Success, string Error)> RegisterDeviceAsync(object data)
            => await CallNoContent("api/identity/register-device", data);

        public async Task<(bool Success, DeviceCheckResponse? Data, string Error)> CheckDeviceAsync(object data)
            => await CallWithData<DeviceCheckResponse>("api/identity/check-device", data);

        public async Task<(bool Success, MyDevicesResponse? Data, string Error)> GetMyDevicesAsync()
            => await CallGetData<MyDevicesResponse>("api/identity/my-devices");

        // ───────────── TOKEN MANAGEMENT ─────────────
        public async Task<(bool Success, TokenResponse? Data, string Error)> RefreshTokenAsync()
            => await CallWithData<TokenResponse>("api/identity/refresh-token", null);

        // ───────────── SMS & COMMUNICATION ─────────────
        public async Task<(bool Success, string Error)> SendSmsAsync(object data)
            => await CallNoContent("api/sms/send", data);

        // ───────────── SECURITY FEATURES ─────────────
        public async Task<(bool Success, dynamic? Data, string Error)> ChangePasswordAsync(object data)
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/change-password", HttpMethod.Post, data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                return (false, null, ex.Message);
            }
        }

        public async Task<(bool Success, AccountStatusResponse? Data, string Error)> GetAccountStatusAsync()
            => await CallGetData<AccountStatusResponse>("api/security/account-status");

        public async Task<(bool Success, ActiveSessionsResponse? Data, string Error)> GetActiveSessionsAsync()
            => await CallGetData<ActiveSessionsResponse>("api/security/active-sessions");

        public async Task<(bool Success, SecurityQuestionResponse? Data, string Error)> GetSecurityQuestionAsync()
            => await CallGetData<SecurityQuestionResponse>("api/security/security-question");

        public async Task<(bool Success, string Error)> SetSecurityQuestionAsync(object data)
            => await CallNoContent("api/security/security-question", data);

        public async Task<(bool Success, SecurityAnswerResponse? Data, string Error)> VerifySecurityAnswerAsync(object data)
            => await CallWithData<SecurityAnswerResponse>("api/security/verify-security-answer", data);

        public async Task<(bool Success, PasswordBreachResponse? Data, string Error)> CheckPasswordBreachAsync(object data)
            => await CallWithData<PasswordBreachResponse>("api/security/check-password-breach", data);

        // ───────────── CONNECTIVITY TEST ─────────────
        public async Task<(bool Success, string Message)> TestBackendConnectivityAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/identity/my-devices");
                return response.IsSuccessStatusCode
                    ? (true, "Backend is reachable and responding")
                    : (false, $"Backend returned status: {response.StatusCode}");
            }
            catch (TaskCanceledException) { return (false, "Request timeout - backend may be down"); }
            catch (HttpRequestException ex) { return (false, $"Network error: {ex.Message}"); }
            catch (Exception ex) { return (false, $"Unexpected error: {ex.Message}"); }
        }

        /* ═══════════════════════════════════════════════════════════════
           INTERNAL HELPER METHODS
           ═══════════════════════════════════════════════════════════════ */

        private async Task<(bool Success, T? Data, string Error)> CallWithData<T>(string endpoint, object? data)
        {
            try { return (true, await PostAsync<T>(endpoint, data), string.Empty); }
            catch (Exception ex) { return (false, default, ex.Message); }
        }

        private async Task<(bool Success, T? Data, string Error)> CallGetData<T>(string endpoint)
        {
            try { return (true, await GetAsync<T>(endpoint), string.Empty); }
            catch (Exception ex) { return (false, default, ex.Message); }
        }

        private async Task<(bool Success, string Error)> CallNoContent(string endpoint, object? data)
        {
            try { await PostAsync<object>(endpoint, data); return (true, string.Empty); }
            catch (Exception ex) { return (false, ex.Message); }
        }

        private async Task<T?> GetAsync<T>(string endpoint)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/{endpoint}");
            AddAuthorizationHeader(request);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            throw await CreateHttpException(response);
        }

        private async Task<T?> PostAsync<T>(string endpoint, object? data)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/{endpoint}")
            {
                Content = new StringContent(
                    data != null ? JsonSerializer.Serialize(data) : "{}",
                    Encoding.UTF8,
                    "application/json")
            };

            AddAuthorizationHeader(request);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            throw await CreateHttpException(response);
        }

        private void AddAuthorizationHeader(HttpRequestMessage request)
        {
            var session = _ctx.HttpContext?.Session;
            var token = session?.GetString("JwtToken")
                     ?? session?.GetString("PendingLoginToken")
                     ?? session?.GetString("NewUserToken");

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private static async Task<HttpRequestException> CreateHttpException(HttpResponseMessage response)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return new HttpRequestException($"API returned {response.StatusCode}: {errorContent}");
        }
        /* ═══════════════════════════════════════════════════════════════
   SECURITY API METHODS - ADD THESE TO YOUR EXISTING IamApiService
   ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Rotate TOTP secret for enhanced security
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> RotateTotpSecretAsync()
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/rotate-totp-secret", HttpMethod.Post, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rotating TOTP secret");
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Rotate backup codes - generate new backup codes
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> RotateBackupCodesAsync()
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/rotate-backup-codes", HttpMethod.Post, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rotating backup codes");
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Revoke a specific session by session ID
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> RevokeSessionAsync(int sessionId)
        {
            try
            {
                return await CallApiAsync<dynamic>($"api/security/revoke-session/{sessionId}", HttpMethod.Post, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking session {SessionId}", sessionId);
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Logout from all devices - terminate all user sessions
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> LogoutAllDevicesAsync()
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/logout-all-devices", HttpMethod.Post, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging out from all devices");
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Get security analytics data (admin only)
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> GetSecurityAnalyticsAsync()
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/analytics", HttpMethod.Get, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting security analytics");
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Get personal security alerts for current user
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> GetPersonalSecurityAlertsAsync()
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/security-alerts", HttpMethod.Get, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting personal security alerts");
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Get password history for current user
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> GetPasswordHistoryAsync()
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/password-history", HttpMethod.Get, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting password history");
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Emergency lockdown - secure account immediately
        /// </summary>
        public async Task<(bool Success, dynamic? Data, string Error)> EmergencyLockdownAsync(object requestData)
        {
            try
            {
                return await CallApiAsync<dynamic>("api/security/emergency-lockdown", HttpMethod.Post, requestData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating emergency lockdown");
                return (false, null, ex.Message);
            }
        }

    
        /* ═══════════════════════════════════════════════════════════════
           HELPER METHOD - ADD THIS IF NOT EXISTS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Generic API call helper method
        /// </summary>
        private async Task<(bool Success, T? Data, string Error)> CallApiAsync<T>(string endpoint, HttpMethod method, object? data)
        {
            try
            {
                var request = new HttpRequestMessage(method, $"{_baseUrl}/{endpoint}");

                // Add authorization header
                AddAuthorizationHeader(request);

                // Add content if POST/PUT
                if (data != null && (method == HttpMethod.Post || method == HttpMethod.Put))
                {
                    var json = JsonSerializer.Serialize(data);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    if (string.IsNullOrEmpty(content))
                        return (true, default(T), string.Empty);

                    var result = JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return (true, result, string.Empty);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return (false, default(T), $"API returned {response.StatusCode}: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API call failed for endpoint: {Endpoint}", endpoint);
                return (false, default(T), ex.Message);
            }
        }



    }
}

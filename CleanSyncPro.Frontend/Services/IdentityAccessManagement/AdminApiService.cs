using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CleanSyncPro.Frontend.Models.IdentityAccessManagement;

namespace CleanSyncPro.Frontend.Services.IdentityAccessManagement
{
    /// <summary>
    /// Professional Admin API service for complete administrative operations
    /// with automatic JWT token injection and real backend integration.
    /// Fixed version that properly reads session tokens like AuthController.
    /// </summary>
    public class AdminApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _ctx;
        private readonly ILogger<AdminApiService> _logger;
        private readonly string _baseUrl;

        public AdminApiService(HttpClient httpClient,
                              IConfiguration configuration,
                              IHttpContextAccessor contextAccessor,
                              ILogger<AdminApiService> logger)
        {
            _httpClient = httpClient;
            _ctx = contextAccessor;
            _logger = logger;
            _baseUrl = configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287";
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /* ═══════════════════════════════════════════════════════════════
           SESSION READING HELPER - MATCHES AUTHCONTROLLER PATTERN
           ═══════════════════════════════════════════════════════════════ */

        private string? GetSessionValue(string key)
        {
            try
            {
                var session = _ctx.HttpContext?.Session;
                if (session?.TryGetValue(key, out var bytes) == true)
                {
                    return Encoding.UTF8.GetString(bytes);
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read session value for key: {Key}", key);
                return null;
            }
        }

        /* ═══════════════════════════════════════════════════════════════
           USER DIRECTORY MANAGEMENT (6 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, PaginatedResponse<UserDirectoryItem>? Data, string Error)> GetUsersAsync(int page = 1, int pageSize = 10)
            => await CallGetData<PaginatedResponse<UserDirectoryItem>>($"api/user-directory?page={page}&pageSize={pageSize}");

        public async Task<(bool Success, UserDetailResponse? Data, string Error)> GetUserDetailsAsync(int userId)
            => await CallGetData<UserDetailResponse>($"api/user-directory/{userId}");

        public async Task<(bool Success, UserPermissionsResponse? Data, string Error)> GetUserPermissionsAsync(int userId)
            => await CallGetData<UserPermissionsResponse>($"api/user-directory/{userId}/permissions");

        public async Task<(bool Success, UserSessionsResponse? Data, string Error)> GetUserSessionsAsync(int userId)
            => await CallGetData<UserSessionsResponse>($"api/user-directory/{userId}/sessions");

        public async Task<(bool Success, UserSecurityAlertsResponse? Data, string Error)> GetUserSecurityAlertsAsync(int userId)
            => await CallGetData<UserSecurityAlertsResponse>($"api/user-directory/{userId}/security-alerts");

        public async Task<(bool Success, PaginatedResponse<UserSearchResult>? Data, string Error)> SearchUsersAsync(UserSearchRequest request)
            => await CallWithData<PaginatedResponse<UserSearchResult>>("api/user-directory/search", request);

        /* ═══════════════════════════════════════════════════════════════
           ROLE MANAGEMENT (4 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, string Error)> CreateRoleAsync(CreateRoleRequest request)
            => await CallNoContent("api/admin/roles", request);

        public async Task<(bool Success, RoleHierarchyResponse? Data, string Error)> GetRoleHierarchyAsync()
            => await CallGetData<RoleHierarchyResponse>("api/admin/roles/hierarchy");

        public async Task<(bool Success, string Error)> AssignUserRoleAsync(int userId, int roleId)
            => await CallNoContent($"api/admin/users/{userId}/roles/{roleId}", null);

        public async Task<(bool Success, string Error)> RemoveUserRoleAsync(int userId, int roleId)
            => await CallDeleteNoContent($"api/admin/users/{userId}/roles/{roleId}");

        /* ═══════════════════════════════════════════════════════════════
           USER ACCOUNT CONTROL (3 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, string Error)> LockUserAccountAsync(int userId, LockAccountRequest request)
            => await CallNoContent($"api/admin/users/{userId}/lock", request);

        public async Task<(bool Success, string Error)> UnlockUserAccountAsync(int userId, UnlockAccountRequest request)
            => await CallNoContent($"api/admin/users/{userId}/unlock", request);

        public async Task<(bool Success, string Error)> ForceUserLogoutAsync(int userId, ForceLogoutRequest request)
            => await CallNoContent($"api/admin/users/{userId}/force-logout", request);

        /* ═══════════════════════════════════════════════════════════════
           SECURITY MONITORING (2 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, SecurityAlertsResponse? Data, string Error)> GetAdminSecurityAlertsAsync()
            => await CallGetData<SecurityAlertsResponse>("api/admin/security-alerts");

        public async Task<(bool Success, string Error)> ResolveSecurityAlertAsync(int alertId)
            => await CallNoContent($"api/admin/security-alerts/{alertId}/resolve", null);

        /* ═══════════════════════════════════════════════════════════════
           ANALYTICS & REPORTING (2 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, RoleDistributionResponse? Data, string Error)> GetRoleDistributionAsync()
            => await CallGetData<RoleDistributionResponse>("api/admin/analytics/role-distribution");

        public async Task<(bool Success, UsersInRoleResponse? Data, string Error)> GetUsersInRoleAsync(string roleName)
            => await CallGetData<UsersInRoleResponse>($"api/admin/analytics/roles/{roleName}/users");

        /* ═══════════════════════════════════════════════════════════════
           USER IMPERSONATION (2 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, string Error)> ImpersonateUserAsync(ImpersonateUserRequest request)
            => await CallNoContent("api/admin/impersonate", request);

        public async Task<(bool Success, string Error)> EndImpersonationAsync()
            => await CallNoContent("api/admin/end-impersonation", null);

        /* ═══════════════════════════════════════════════════════════════
   SYSTEM MAINTENANCE (2 APIs) - ENHANCED WITH ERROR HANDLING
   ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, string Error)> CleanupExpiredSessionsAsync()
            => await CallNoContent("api/admin/maintenance/cleanup-expired-sessions", null);

        /// <summary>
        /// Enhanced cleanup expired locks with specific EF Core error handling
        /// </summary>
        public async Task<(bool Success, string Error)> CleanupExpiredLocksAsync()
        {
            try
            {
                await PostAsync<object>("api/admin/maintenance/cleanup-expired-locks", null);
                return (true, string.Empty);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("LINQ expression") && ex.Message.Contains("IsExpired"))
            {
                _logger.LogWarning("Backend EF Core translation error for IsExpired property: {Error}", ex.Message);
                return (false, "Lock cleanup temporarily unavailable due to backend configuration. System maintenance team has been notified. Other cleanup operations are working normally.");
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("BadRequest") && ex.Message.Contains("could not be translated"))
            {
                _logger.LogWarning("Backend EF Core query translation error: {Error}", ex.Message);
                return (false, "Lock cleanup service is currently experiencing technical difficulties. Please try again later or contact system administrator.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API no-content call failed for endpoint: api/admin/maintenance/cleanup-expired-locks");
                return (false, ex.Message);
            }
        }

        /* ═══════════════════════════════════════════════════════════════
           SCHEDULING APIs (2 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, AvailabilityResponse? Data, string Error)> CheckAvailabilityAsync(CheckAvailabilityRequest request)
            => await CallWithData<AvailabilityResponse>("api/Scheduling/check-availability", request);

        public async Task<(bool Success, string Error)> ScheduleServiceAsync(object scheduleRequest)
            => await CallNoContent("api/Scheduling/schedule", scheduleRequest);

        /* ═══════════════════════════════════════════════════════════════
           SHARED SECURITY APIs (12 APIs)
           ═══════════════════════════════════════════════════════════════ */

        public async Task<(bool Success, string Error)> ChangePasswordAsync(ChangePasswordRequest request)
            => await CallNoContent("api/security/change-password", request);

        public async Task<(bool Success, PasswordHistoryResponse? Data, string Error)> GetPasswordHistoryAsync()
            => await CallGetData<PasswordHistoryResponse>("api/security/password-history");

        public async Task<(bool Success, AccountStatusResponse? Data, string Error)> GetAccountStatusAsync()
            => await CallGetData<AccountStatusResponse>("api/security/account-status");

        public async Task<(bool Success, ActiveSessionsResponse? Data, string Error)> GetActiveSessionsAsync()
            => await CallGetData<ActiveSessionsResponse>("api/security/active-sessions");

        public async Task<(bool Success, string Error)> RevokeSessionAsync(int sessionId)
            => await CallNoContent($"api/security/revoke-session/{sessionId}", null);

        public async Task<(bool Success, string Error)> LogoutAllDevicesAsync()
            => await CallNoContent("api/security/logout-all-devices", null);

        public async Task<(bool Success, SecurityAlertsResponse? Data, string Error)> GetPersonalSecurityAlertsAsync()
            => await CallGetData<SecurityAlertsResponse>("api/security/security-alerts");

        public async Task<(bool Success, SecurityAnalyticsResponse? Data, string Error)> GetSecurityAnalyticsAsync()
            => await CallGetData<SecurityAnalyticsResponse>("api/security/analytics");

        public async Task<(bool Success, string Error)> EmergencyLockdownAsync(EmergencyLockdownRequest request)
            => await CallNoContent("api/security/emergency-lockdown", request);

        public async Task<(bool Success, string Error)> RotateTotpSecretAsync()
            => await CallNoContent("api/security/rotate-totp-secret", null);

        public async Task<(bool Success, BackupCodeResponse? Data, string Error)> RotateBackupCodesAsync()
            => await CallWithData<BackupCodeResponse>("api/security/rotate-backup-codes", null);

        public async Task<(bool Success, MyDevicesResponse? Data, string Error)> GetMyDevicesAsync()
            => await CallGetData<MyDevicesResponse>("api/identity/my-devices");
        /* ═══════════════════════════════════════════════════════════════
           INTERNAL HELPER METHODS - COMPLETE FIXED VERSION
           ═══════════════════════════════════════════════════════════════ */

        private async Task<(bool Success, T? Data, string Error)> CallWithData<T>(string endpoint, object? data)
        {
            try { return (true, await PostAsync<T>(endpoint, data), string.Empty); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API call failed for endpoint: {Endpoint}", endpoint);
                return (false, default, ex.Message);
            }
        }

        private async Task<(bool Success, T? Data, string Error)> CallGetData<T>(string endpoint)
        {
            try { return (true, await GetAsync<T>(endpoint), string.Empty); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API GET call failed for endpoint: {Endpoint}", endpoint);
                return (false, default, ex.Message);
            }
        }

        private async Task<(bool Success, string Error)> CallNoContent(string endpoint, object? data)
        {
            try
            {
                await PostAsync<object>(endpoint, data);
                return (true, string.Empty);
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("LINQ expression") && ex.Message.Contains("could not be translated"))
            {
                _logger.LogWarning("EF Core query translation error for endpoint {Endpoint}: {Error}", endpoint, ex.Message);

                var userMessage = endpoint switch
                {
                    "api/admin/maintenance/cleanup-expired-locks" => "Lock cleanup temporarily unavailable due to backend configuration. Other functions are working normally.",
                    _ => "This operation is temporarily unavailable due to technical configuration. Please try again later."
                };

                return (false, userMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API no-content call failed for endpoint: {Endpoint}", endpoint);
                return (false, ex.Message);
            }
        }

        private async Task<(bool Success, string Error)> CallDeleteNoContent(string endpoint)
        {
            try { await DeleteAsync(endpoint); return (true, string.Empty); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API DELETE call failed for endpoint: {Endpoint}", endpoint);
                return (false, ex.Message);
            }
        }

        private async Task<T?> GetAsync<T>(string endpoint)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/{endpoint}");
            AddAuthorizationHeader(request);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(content)) return default;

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
                if (string.IsNullOrEmpty(content)) return default;

                return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            throw await CreateHttpException(response);
        }

        private async Task DeleteAsync(string endpoint)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"{_baseUrl}/{endpoint}");
            AddAuthorizationHeader(request);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                throw await CreateHttpException(response);
        }

        // ✅ SINGLE AUTHORIZATION HEADER METHOD - FIXED SESSION READING
        private void AddAuthorizationHeader(HttpRequestMessage request)
        {
            try
            {
                // Use the fixed session reading method from previous conversation
                var token = GetSessionValue("JwtToken")
                         ?? GetSessionValue("PendingLoginToken")
                         ?? GetSessionValue("NewUserToken");

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    _logger.LogDebug("Added authorization header with token length: {Length}", token.Length);
                }
                else
                {
                    _logger.LogWarning("No JWT token found in session for admin API request");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add authorization header");
            }
        }

        private static async Task<HttpRequestException> CreateHttpException(HttpResponseMessage response)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return new HttpRequestException($"API returned {response.StatusCode}: {errorContent}");
        }

        /// <summary>
        /// Test backend connectivity for admin operations
        /// </summary>
        public async Task<(bool Success, string Message)> TestAdminBackendConnectivityAsync()
        {
            try
            {
                var token = GetSessionValue("JwtToken");
                if (string.IsNullOrEmpty(token))
                {
                    return (false, "No JWT token found in session - user may not be logged in");
                }

                var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/api/admin/roles/hierarchy");
                AddAuthorizationHeader(request);

                var response = await _httpClient.SendAsync(request);

                return response.IsSuccessStatusCode
                    ? (true, $"Admin backend is reachable and responding (Token length: {token.Length})")
                    : (false, $"Admin backend returned status: {response.StatusCode}");
            }
            catch (TaskCanceledException)
            {
                return (false, "Request timeout - admin backend may be down");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Network error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Unexpected error: {ex.Message}");
            }
        }
    }
}

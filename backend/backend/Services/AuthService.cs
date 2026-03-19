using backend.Data;
using System.Text;
using System.Text.Json;
using static backend.Models.Model;

namespace backend.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }

    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly ILogger<AuthService> _logger;

        public AuthService(HttpClient httpClient, IConfiguration config, AppDbContext db, ILogger<AuthService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _db = db;
            _logger = logger;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var apiUrl = _config["ExternalApi:BaseUrl"]!;
            var deviceId = _config["ExternalApi:DeviceId"] ?? "D001";

            // Build request body matching the spec exactly
            var externalRequest = new ExternalApiRequest
            {
                API_Action = "GetLoginData",
                Device_Id = deviceId,
                Sync_Time = "",
                Company_Code = request.Email,
                API_Body = new ExternalApiBody
                {
                    Username = request.Email,
                    Pw = request.Password
                }
            };

            var json = JsonSerializer.Serialize(externalRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var httpResponse = await _httpClient.PostAsync(apiUrl, content);
                var responseBody = await httpResponse.Content.ReadAsStringAsync();
                _logger.LogInformation("External API response: {Response}", responseBody);

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var apiResult = JsonSerializer.Deserialize<ExternalApiResponse>(responseBody, options);

                // Treat any response with User_Locations as success
                bool isSuccess = apiResult?.User_Locations != null && apiResult.User_Locations.Count > 0;

                if (!isSuccess)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = apiResult?.Message ?? "Invalid credentials. Please try again."
                    };
                }

                // Save User_Locations to database
                await SaveUserLocationsAsync(apiResult!.User_Locations!);

                return new LoginResponse
                {
                    Success = true,
                    Message = "Login successful.",
                    User_Locations = apiResult.User_Locations
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling external login API");
                return new LoginResponse
                {
                    Success = false,
                    Message = "An error occurred while communicating with the authentication server."
                };
            }
        }

        private async Task SaveUserLocationsAsync(List<UserLocation> locations)
        {
            // Clear existing records and re-save (fresh login)
            _db.Location_Details.RemoveRange(_db.Location_Details);
            await _db.SaveChangesAsync();

            var entities = locations.Select(l => new LocationDetail
            {
                Location_Code = l.Location_Code,
                Location_Name = l.Location_Name
            }).ToList();

            await _db.Location_Details.AddRangeAsync(entities);
            await _db.SaveChangesAsync();
        }
    }
}


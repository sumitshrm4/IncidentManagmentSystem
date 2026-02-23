using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IncidentApi.Models;
using Microsoft.Extensions.Configuration;

namespace IncidentApi.Services
{
    public class NotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        public NotificationService(IConfiguration config, IHttpClientFactory httpFactory)
        {
            _config = config;
            _httpClient = httpFactory.CreateClient();
        }

        public async Task NotifyIncidentCreatedAsync(Incident incident)
        {
            var functionUrl = _config["Azure:NotificationFunctionUrl"];
            if (!string.IsNullOrEmpty(functionUrl))
            {
                var payload = JsonSerializer.Serialize(new { incident.Id, incident.Title, incident.Severity, incident.Status });
                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                await _httpClient.PostAsync(functionUrl, content);
            }
        }
    }
}

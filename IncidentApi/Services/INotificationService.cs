using System.Threading.Tasks;
using IncidentApi.Models;

namespace IncidentApi.Services
{
    public interface INotificationService
    {
        Task NotifyIncidentCreatedAsync(Incident incident);
    }
}

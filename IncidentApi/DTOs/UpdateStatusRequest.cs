using IncidentApi.Models;

namespace IncidentApi.DTOs
{
    public class UpdateStatusRequest
    {
        public IncidentStatus Status { get; set; }
    }
}

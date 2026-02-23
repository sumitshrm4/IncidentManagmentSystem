using Microsoft.AspNetCore.Http;
using IncidentApi.Models;

namespace IncidentApi.DTOs
{
    public class CreateIncidentRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Severity Severity { get; set; }
        public IFormFile Attachment { get; set; }
    }
}

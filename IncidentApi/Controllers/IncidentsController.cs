using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IncidentApi.Data;
using IncidentApi.Models;
using IncidentApi.DTOs;
using IncidentApi.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IncidentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentsController : ControllerBase
    {
        private readonly IncidentsDbContext _db;
        private readonly IBlobService _blobService;
        private readonly INotificationService _notification;

        public IncidentsController(IncidentsDbContext db, IBlobService blobService, INotificationService notification)
        {
            _db = db;
            _blobService = blobService;
            _notification = notification;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Severity? severity, [FromQuery] IncidentStatus? status)
        {
            var query = _db.Incidents.AsQueryable();
            if (severity.HasValue) query = query.Where(i => i.Severity == severity.Value);
            if (status.HasValue) query = query.Where(i => i.Status == status.Value);
            var list = await query.OrderByDescending(i => i.CreatedAt).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        [RequestSizeLimit(10_000_000)]
        public async Task<IActionResult> Create([FromForm] CreateIncidentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title)) return BadRequest("Title is required");

            string attachmentUrl = null;
            string attachmentFileName = null;
            if (request.Attachment != null && request.Attachment.Length > 0)
            {
                using var stream = request.Attachment.OpenReadStream();
                attachmentUrl = await _blobService.UploadFileAsync(stream, request.Attachment.FileName, request.Attachment.ContentType);
                attachmentFileName = request.Attachment.FileName;
            }

            var incident = new Incident
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Severity = request.Severity,
                Status = IncidentStatus.Open,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                AttachmentFileName = attachmentFileName,
                AttachmentUrl = attachmentUrl
            };

            _db.Incidents.Add(incident);
            await _db.SaveChangesAsync();

            await _notification.NotifyIncidentCreatedAsync(incident);

            return CreatedAtAction(nameof(GetById), new { id = incident.Id }, incident);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var incident = await _db.Incidents.FindAsync(id);
            if (incident == null) return NotFound();
            return Ok(incident);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest req)
        {
            var incident = await _db.Incidents.FindAsync(id);
            if (incident == null) return NotFound();
            incident.Status = req.Status;
            incident.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}

using System.IO;
using System.Threading.Tasks;

namespace IncidentApi.Services
{
    public interface IBlobService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType);
    }
}

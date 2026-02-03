using System.IO;
using System.Threading.Tasks;

namespace TicketsMicroService.Domain.Interfaces;

public interface IStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName);
    Task DeleteFileAsync(string publicId);
}

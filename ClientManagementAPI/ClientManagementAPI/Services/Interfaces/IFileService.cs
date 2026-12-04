using ClientManagementAPI.DTO.FileDTO;

namespace ClientManagementAPI.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file);

        bool DeleteFile(string fileName);

        string GetFilePath(string fileName);
    }

}

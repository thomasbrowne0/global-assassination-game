namespace GlobalAssassination.Core.Interfaces;

public interface IBlobStorageService
{
    Task<string> UploadImageAsync(Stream imageStream, string fileName, string containerName = "images");
    Task<string> UploadImageAsync(byte[] imageData, string fileName, string containerName = "images");
    Task<bool> DeleteImageAsync(string imageUrl);
    Task<Stream> DownloadImageAsync(string imageUrl);
    Task<string> GetImageUrlAsync(string fileName, string containerName = "images");
}

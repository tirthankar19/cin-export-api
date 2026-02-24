namespace cin_export_api.Services
{
    public interface IS3PresignedUrlService
    {
        Task<List<(string Key, string Url)>> GeneratePresignedUrlsAsync(int maxCount);
    }
}

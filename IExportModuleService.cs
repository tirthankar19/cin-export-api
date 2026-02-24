namespace cin_export_api.Services
{
    public interface IExportModuleService
    {
        Task<bool?> CheckDocumentHashAsync(string documentId, string hashKey);
    }
}

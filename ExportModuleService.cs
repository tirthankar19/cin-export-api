using cin_export_api.DataAccess.Repository;

namespace cin_export_api.Services
{
    public class ExportModuleService:IExportModuleService
    {
        private readonly IUploadedDocumentRepository _repository;

        public ExportModuleService(IUploadedDocumentRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool?> CheckDocumentHashAsync(string documentId, string hashKey)
        {
            var storedHash = await _repository.GetDocumentHashAsync(documentId);
            if (storedHash == null)
                return null; // Not found

            return storedHash == hashKey;
        }
    }
}

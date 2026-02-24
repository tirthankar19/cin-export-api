using cin_export_api.DataAccess.Entites;

namespace cin_export_api.Services
{
    public interface IUploadedDocumentService
    {
        Task<UploadedDocument> CreateAsync(UploadedDocument document);
        Task<IEnumerable<UploadedDocument>> GetAllAsync();
        Task<UploadedDocument> GetByIdAsync(int id);
    }
}

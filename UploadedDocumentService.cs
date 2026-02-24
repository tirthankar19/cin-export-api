using cin_export_api.DataAccess.Entites;
using cin_export_api.DataAccess.Repository;

namespace cin_export_api.Services
{
    public class UploadedDocumentService:IUploadedDocumentService
    {
        private readonly IUploadedDocumentRepository _uploadedDocumentRepository;

        public UploadedDocumentService(IUploadedDocumentRepository uploadedDocumentRepository)
        {
            _uploadedDocumentRepository = uploadedDocumentRepository;
        }

        public async Task<UploadedDocument> CreateAsync(UploadedDocument document)
        {
            document.ExportDate = DateTime.UtcNow;
            return await _uploadedDocumentRepository.AddAsync(document);
        }

        public async Task<IEnumerable<UploadedDocument>> GetAllAsync()
        {
            return await _uploadedDocumentRepository.GetAllAsync();
        }

        public async Task<UploadedDocument> GetByIdAsync(int id)
        {
            return await _uploadedDocumentRepository.GetByIdAsync(id);
        }
    }
}

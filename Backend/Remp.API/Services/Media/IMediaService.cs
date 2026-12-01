
using Remp.Models.Enums;
using Remp.Models.Results;

namespace Remp.API.Services.Media;

public interface IMediaService
{
    public Task<bool> DeleteAsync(int id, string userId);
    public Task<UploadMediaResult> UploadAsync(int listingCaseId, string userId, MediaType mediaType, string fileName, Stream content, string contentType, CancellationToken cancellationToken);
}
using BookWise.Application.Common.Interfaces;

namespace BookWise.Infrastructure.Storage;

public sealed class CoverImageService : ICoverImageService
{
    public string GetCoverImageUrl(string blobPath)
    {
        if (string.IsNullOrWhiteSpace(blobPath))
        {
            return string.Empty;
        }

        // Keep local/dev behavior simple; production can replace this with an Azure Blob-backed implementation.
        return blobPath;
    }
}

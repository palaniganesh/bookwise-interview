namespace BookWise.Application.Common.Interfaces;

/// <summary>
/// Resolves a blob path to a publicly accessible cover image URL.
/// Implementations in Infrastructure use Azure Blob Storage.
/// </summary>
public interface ICoverImageService
{
    string GetCoverImageUrl(string blobPath);
}

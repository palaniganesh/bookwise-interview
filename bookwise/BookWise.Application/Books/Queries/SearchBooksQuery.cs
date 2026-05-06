using BookWise.Application.Books.DTOs;
using BookWise.Application.Common.Interfaces;
using BookWise.Application.Common.Models;
using BookWise.Domain.Interfaces;
using MediatR;

namespace BookWise.Application.Books.Queries;

public record SearchBooksQuery(
    string? SearchTerm,
    string? Genre,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<BookSummaryDto>>;

public class SearchBooksQueryHandler : IRequestHandler<SearchBooksQuery, PagedResult<BookSummaryDto>>
{
    private readonly IBookRepository _bookRepository;
    private readonly ICacheService _cacheService;
    private readonly ICoverImageService _coverImageService;

    public SearchBooksQueryHandler(
        IBookRepository bookRepository,
        ICacheService cacheService,
        ICoverImageService coverImageService)
    {
        _bookRepository = bookRepository;
        _cacheService = cacheService;
        _coverImageService = coverImageService;
    }

    public async Task<PagedResult<BookSummaryDto>> Handle(
        SearchBooksQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = BuildCacheKey(request);

        // TODO (Story 1): Attempt to retrieve from cache before hitting the database.
        // Consider: What is an appropriate TTL for search results?
        // Consider: How do you invalidate this cache when a book's status changes?

        var (books, totalCount) = await _bookRepository.SearchAsync(
            request.SearchTerm,
            request.Genre,
            request.Page,
            request.PageSize,
            cancellationToken);

        var dtos = books.Select(b => new BookSummaryDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Genre = b.Genre,
            Status = b.Status,
            CoverImageUrl = b.CoverImageBlobPath != null
                ? _coverImageService.GetCoverImageUrl(b.CoverImageBlobPath)
                : null
        });

        // TODO (Story 1): Store result in cache before returning.

        return new PagedResult<BookSummaryDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    private static string BuildCacheKey(SearchBooksQuery request)
    {
        // TODO (Story 1): Design a cache key that is unique per search combination.
        return $"books:search:{request.SearchTerm}:{request.Genre}:{request.Page}:{request.PageSize}";
    }
}

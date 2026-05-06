using BookWise.Application.Books.Queries;
using BookWise.Application.Common.Interfaces;
using BookWise.Domain.Entities;
using BookWise.Domain.Enums;
using BookWise.Domain.Interfaces;
using Moq;
using FluentAssertions;

namespace BookWise.Tests.Application.Books;

public class SearchBooksQueryHandlerTests
{
    private readonly Mock<IBookRepository> _bookRepo = new();
    private readonly Mock<ICacheService> _cacheService = new();
    private readonly Mock<ICoverImageService> _coverImageService = new();

    private SearchBooksQueryHandler CreateHandler() => new(
        _bookRepo.Object,
        _cacheService.Object,
        _coverImageService.Object);

    // ── TODO (Story 1): Write a test for cache hit ─────────────────────────
    // Scenario: Cache already has results for the search query.
    // Expected: Database is NOT called; cached results are returned.
    [Fact(Skip = "TODO — implement this test")]
    public async Task Handle_WhenCacheHit_ReturnsCachedResultWithoutDbCall()
    {
        Assert.Fail("Not implemented");
    }

    // ── TODO (Story 1): Write a test for cache miss ────────────────────────
    // Scenario: Cache is empty; database returns results.
    // Expected: Database IS called; result is stored in cache; result is returned.
    [Fact(Skip = "TODO — implement this test")]
    public async Task Handle_WhenCacheMiss_QueriesDbAndPopulatesCache()
    {
        Assert.Fail("Not implemented");
    }
}

using BookWise.Application.Borrowings.Commands;
using BookWise.Application.Common.Interfaces;
using BookWise.Domain.Entities;
using BookWise.Domain.Enums;
using BookWise.Domain.Interfaces;
using Moq;
using FluentAssertions;

namespace BookWise.Tests.Application.Borrowings;

public class BorrowBookCommandHandlerTests
{
    private readonly Mock<IBookRepository> _bookRepo = new();
    private readonly Mock<IMemberRepository> _memberRepo = new();
    private readonly Mock<IBorrowingRepository> _borrowingRepo = new();
    private readonly Mock<IEventPublisher> _eventPublisher = new();
    private readonly Mock<ICacheService> _cacheService = new();

    private BorrowBookCommandHandler CreateHandler() => new(
        _bookRepo.Object,
        _memberRepo.Object,
        _borrowingRepo.Object,
        _eventPublisher.Object,
        _cacheService.Object);

    // ── TODO (Story 2): Write a test for the happy path ───────────────────────
    // Scenario: Book is Available, member has not reached their borrow limit.
    // Expected: BorrowingResultDto is returned with correct DueDate.
    [Fact(Skip = "TODO — implement this test")]
    public async Task Handle_WhenBookAvailableAndMemberUnderLimit_ReturnsBorrowingResult()
    {
        // Arrange

        // Act

        // Assert
        Assert.Fail("Not implemented");
    }

    // ── TODO (Story 2): Write a test for idempotency ───────────────────────
    // Scenario: Member already has an active borrowing for the same book.
    // Expected: Existing borrowing record is returned, no new record created,
    //           no duplicate Service Bus event published.
    [Fact(Skip = "TODO — implement this test")]
    public async Task Handle_WhenAlreadyBorrowed_ReturnsExistingRecord()
    {
        Assert.Fail("Not implemented");
    }

    // ── TODO (Story 2): Write a test for unavailable book ─────────────────
    // Scenario: Book status is Borrowed.
    // Expected: A meaningful exception is thrown.
    [Fact(Skip = "TODO — implement this test")]
    public async Task Handle_WhenBookNotAvailable_ThrowsException()
    {
        Assert.Fail("Not implemented");
    }

    // ── TODO (Story 2): Write a test for borrow limit enforcement ─────────
    // Scenario: Basic member already has 3 active borrowings.
    // Expected: An exception is thrown indicating the limit has been reached.
    [Fact(Skip = "TODO — implement this test")]
    public async Task Handle_WhenBasicMemberAtBorrowLimit_ThrowsException()
    {
        Assert.Fail("Not implemented");
    }
}

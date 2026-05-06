using BookWise.Domain.Enums;

namespace BookWise.Domain.Entities;

public class Member
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public MembershipTier Tier { get; set; } = MembershipTier.Basic;

    public ICollection<BorrowingRecord> BorrowingRecords { get; set; } = new List<BorrowingRecord>();
}

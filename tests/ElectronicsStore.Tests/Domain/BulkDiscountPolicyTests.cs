using ElectronicsStore.Domain.Policies;
using FluentAssertions;

namespace ElectronicsStore.Tests.Domain;

public class BulkDiscountPolicyTests
{
    private readonly BulkDiscountPolicy _policy = new();

    [Theory]
    [InlineData(1, 0)]
    [InlineData(4, 0)]
    [InlineData(5, 5)]
    [InlineData(9, 5)]
    [InlineData(10, 10)]
    [InlineData(19, 10)]
    [InlineData(20, 15)]
    [InlineData(100, 15)]
    public void GetDiscountPercent_ReturnsExpectedTier(int quantity, decimal expectedPercent)
    {
        _policy.GetDiscountPercent(quantity).Should().Be(expectedPercent);
    }

    [Fact]
    public void GetDiscountPercent_AtBoundary4To5_ChangesFromZeroToFivePercent()
    {
        _policy.GetDiscountPercent(4).Should().Be(0m);
        _policy.GetDiscountPercent(5).Should().Be(5m);
    }

    [Fact]
    public void GetDiscountPercent_AtBoundary9To10_ChangesFromFiveToTenPercent()
    {
        _policy.GetDiscountPercent(9).Should().Be(5m);
        _policy.GetDiscountPercent(10).Should().Be(10m);
    }

    [Fact]
    public void GetDiscountPercent_AtBoundary19To20_ChangesFromTenToFifteenPercent()
    {
        _policy.GetDiscountPercent(19).Should().Be(10m);
        _policy.GetDiscountPercent(20).Should().Be(15m);
    }

    [Theory]
    [InlineData(100, 4, 400)]
    [InlineData(100, 5, 475)]
    [InlineData(100, 10, 900)]
    [InlineData(100, 20, 1700)]
    public void CalculateLineTotal_AppliesDiscountCorrectly(decimal unitPrice, int quantity, decimal expectedTotal)
    {
        _policy.CalculateLineTotal(unitPrice, quantity).Should().Be(expectedTotal);
    }

    [Fact]
    public void GetDiscountPercent_ThrowsForZeroOrNegativeQuantity()
    {
        var act = () => _policy.GetDiscountPercent(0);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}

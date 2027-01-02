namespace DeppoApp.Domain.Tests;

public class VolumeDiscountTests
{
    [Theory]
    [InlineData(5, 0)]
    [InlineData(20, 0.05)]
    [InlineData(100, 0.10)]
    public void RateFor_WithValidQuantity_ShouldReturnExpectedRate(int quantity, decimal expectedRate)
    {
        Assert.Equal(expectedRate, VolumeDiscount.RateFor(quantity));
    }

    [Fact]
    public void RateFor_WithNegativeQuantity_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => VolumeDiscount.RateFor(-1));
    }
}

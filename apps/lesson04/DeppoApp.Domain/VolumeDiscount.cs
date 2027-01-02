namespace DeppoApp.Domain;

public static class VolumeDiscount
{
    public static decimal RateFor(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        if (quantity > 50) return 0.10M;
        if (quantity > 10) return 0.05M;

        return 0M;
    }
}

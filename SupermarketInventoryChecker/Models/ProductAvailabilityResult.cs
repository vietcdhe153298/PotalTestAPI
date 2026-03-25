namespace SupermarketInventoryChecker.Models;

internal sealed class ProductAvailabilityResult
{
    public ProductAvailabilityResult(bool existsInStore1, bool existsInStore2)
    {
        ExistsInStore1 = existsInStore1;
        ExistsInStore2 = existsInStore2;
    }

    public bool ExistsInStore1 { get; }

    public bool ExistsInStore2 { get; }

    public bool ExistsInAnyStore => ExistsInStore1 || ExistsInStore2;
}

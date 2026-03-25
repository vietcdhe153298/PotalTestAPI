using System;
using System.Data;
using SupermarketInventoryChecker.Data;
using SupermarketInventoryChecker.Models;

namespace SupermarketInventoryChecker.Services;

internal sealed class InventoryComparisonService
{
    private readonly StoreInventoryDataProvider _dataProvider;

    public InventoryComparisonService(StoreInventoryDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public ProductAvailabilityResult CheckAvailability(ProductSearchCriteria criteria)
    {
        var inventoryDataSet = new DataSet("SupermarketInventory");
        _dataProvider.FillProducts(inventoryDataSet, "Store1Connection", criteria, "Store1Products");
        _dataProvider.FillProducts(inventoryDataSet, "Store2Connection", criteria, "Store2Products");

        DataTable store1Products = inventoryDataSet.Tables["Store1Products"];
        DataTable store2Products = inventoryDataSet.Tables["Store2Products"];

        if (store1Products == null || store2Products == null)
        {
            throw new InvalidOperationException("Unable to load product data from one or both stores.");
        }

        return new ProductAvailabilityResult(
            store1Products.Rows.Count > 0,
            store2Products.Rows.Count > 0);
    }
}

using System;

namespace SupermarketInventoryChecker.Models;

internal sealed class ProductSearchCriteria
{
    public ProductSearchCriteria(string productCode)
    {
        ProductCode = productCode;
    }

    public string ProductCode { get; }

    public string ColumnName => "ProductCode";
}

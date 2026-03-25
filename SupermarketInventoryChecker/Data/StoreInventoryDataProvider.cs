using System;
using System.Data;
using System.Data.Common;
using SupermarketInventoryChecker.Configuration;
using SupermarketInventoryChecker.Models;

namespace SupermarketInventoryChecker.Data;

internal sealed class StoreInventoryDataProvider
{
    public void FillProducts(DataSet inventoryDataSet, string connectionName, ProductSearchCriteria criteria, string tableAlias)
    {
        if (inventoryDataSet == null)
        {
            throw new ArgumentNullException(nameof(inventoryDataSet));
        }

        var connectionSettings = AppConfiguration.GetConnectionString(connectionName);
        DbProviderFactory factory = DbProviderFactories.GetFactory(connectionSettings.ProviderName);

        using DbConnection connection = factory.CreateConnection()
            ?? throw new InvalidOperationException(
                $"Cannot create a connection for provider '{connectionSettings.ProviderName}'.");

        connection.ConnectionString = connectionSettings.ConnectionString;

        using var command = connection.CreateCommand();
        command.CommandText = $@"
SELECT ProductName, ProductCode, ManufactureDate, Origin
FROM Products
WHERE {criteria.ColumnName} = @searchValue";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@searchValue";
        parameter.Value = criteria.ProductCode;
        command.Parameters.Add(parameter);

        using DbDataAdapter adapter = factory.CreateDataAdapter()
            ?? throw new InvalidOperationException(
                $"Cannot create a data adapter for provider '{connectionSettings.ProviderName}'.");

        adapter.SelectCommand = command;

        adapter.Fill(inventoryDataSet, tableAlias);
    }
}

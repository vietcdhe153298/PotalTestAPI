using System;
using SupermarketInventoryChecker.Configuration;
using SupermarketInventoryChecker.Data;
using SupermarketInventoryChecker.Models;
using SupermarketInventoryChecker.Services;

namespace SupermarketInventoryChecker;

internal static class Program
{
    private static void Main()
    {
        var comparisonService = new InventoryComparisonService(new StoreInventoryDataProvider());

        while (true)
        {
            try
            {
                var criteria = LoadSearchCriteria();
                var result = comparisonService.CheckAvailability(criteria);

                if (result.ExistsInStore1 && result.ExistsInStore2)
                {
                    Console.WriteLine(
                        $"Product code '{criteria.ProductCode}' is available in both stores.");
                }
                else if (result.ExistsInStore1)
                {
                    Console.WriteLine(
                        $"Product code '{criteria.ProductCode}' is available in Store 1 only.");
                }
                else if (result.ExistsInStore2)
                {
                    Console.WriteLine(
                        $"Product code '{criteria.ProductCode}' is available in Store 2 only.");
                }
                else
                {
                    Console.WriteLine(
                        $"Product code '{criteria.ProductCode}' was not found in either store.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while checking product availability:");
                Console.WriteLine(ex.Message);
            }

            Console.Write("Do you want to check another product code? (Y/N): ");
            string answer = Console.ReadLine();
            Console.WriteLine();

            if (!string.Equals(answer?.Trim(), "Y", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
        }
    }

    private static ProductSearchCriteria LoadSearchCriteria()
    {
        string productCode = ReadProductCode();
        return new ProductSearchCriteria(productCode);
    }

    private static string ReadProductCode()
    {
        Console.Write("Enter the product code to check: ");
        string searchValue = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(searchValue))
        {
            throw new InvalidOperationException("Product code is required.");
        }

        return searchValue.Trim();
    }
}

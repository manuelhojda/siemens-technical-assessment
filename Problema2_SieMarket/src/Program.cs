using System;
using System.Collections.Generic;

public class OrderItem
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class Order
{
    public string CustomerName { get; set; } = "";
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    // Requirement 2.2: Calculate final price with 10% discount if total > 500
    public decimal CalculateFinalPrice()
    {
        decimal total = 0m;

        foreach (var item in Items)
        {
            total += item.Quantity * item.UnitPrice;
        }

        if (total > 500m)
        {
            total *= 0.90m; // Applying 10% discount
        }

        return total;
    }
}

public class StoreAnalytics
{
    // Requirement 2.3: Find the customer who spent the most money
    public string GetTopSpenderName(List<Order> allOrders)
    {
        if (allOrders == null || allOrders.Count == 0) return "No Data";

        var customerSpent = new Dictionary<string, decimal>();

        foreach (var order in allOrders)
        {
            decimal orderTotal = order.CalculateFinalPrice();

            if (customerSpent.ContainsKey(order.CustomerName))
                customerSpent[order.CustomerName] += orderTotal;
            else
                customerSpent[order.CustomerName] = orderTotal;
        }

        string topCustomer = "";
        decimal maxSpent = -1m;

        foreach (var entry in customerSpent)
        {
            if (entry.Value > maxSpent)
            {
                maxSpent = entry.Value;
                topCustomer = entry.Key;
            }
        }

        return topCustomer;
    }

    // Requirement 2.4 (Bonus): Get products and their total quantity sold
    public List<KeyValuePair<string, int>> GetPopularProducts(List<Order> allOrders)
    {
        if (allOrders == null) return new List<KeyValuePair<string, int>>();

        var productSales = new Dictionary<string, int>();

        foreach (var order in allOrders)
        {
            foreach (var item in order.Items)
            {
                if (productSales.ContainsKey(item.ProductName))
                    productSales[item.ProductName] += item.Quantity;
                else
                    productSales[item.ProductName] = item.Quantity;
            }
        }

        var sortedList = new List<KeyValuePair<string, int>>(productSales);
        
        // Sorting by quantity descending using a simple comparison
        sortedList.Sort((a, b) => b.Value.CompareTo(a.Value));

        return sortedList;
    }
}

public class Program
{
    public static void Main()
    {
        var orders = new List<Order>
        {
            new Order
            {
                CustomerName = "Popescu Marian",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Smartwatch", Quantity = 1, UnitPrice = 450m },
                    new OrderItem { ProductName = "Cable", Quantity = 2, UnitPrice = 30m }
                } // Total: 510 -> Discount applied: 459
            },
            new Order
            {
                CustomerName = "Andrei Pop",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Keyboard", Quantity = 1, UnitPrice = 120m },
                    new OrderItem { ProductName = "Mouse", Quantity = 1, UnitPrice = 80m }
                } // Total: 200
            },
            new Order
            {
                CustomerName = "Popescu Marian",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Mouse", Quantity = 2, UnitPrice = 80m }
                } // Total: 160
            }
        };

        var analytics = new StoreAnalytics();

        Console.WriteLine("=== SieMarket Store Analytics ===");
        Console.WriteLine("---------------------------------");

        // Test 2.2: Final Price check for the first order (Popescu Marian)
        Console.WriteLine($"Order 1 Final Price (Popescu Marian): {orders[0].CalculateFinalPrice()} EUR");

        // Test 2.3: Top Spender check
        Console.WriteLine($"Top Spender Name: {analytics.GetTopSpenderName(orders)}");

        // Test 2.4: Popular Products check
        Console.WriteLine("\nPopular Products Ranking:");
        var popular = analytics.GetPopularProducts(orders);
        foreach (var p in popular)
        {
            Console.WriteLine($"- {p.Key}: {p.Value} units sold");
        }
        
        Console.WriteLine("---------------------------------");
    }
}
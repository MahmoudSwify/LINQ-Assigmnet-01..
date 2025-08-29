
// LINQ Assignment 01 

using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

class Order { public int Id { get; set; } public DateTime Date { get; set; } public decimal Total { get; set; } }
class Customer
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<Order> Orders { get; set; } = new();
}

class Program
{
    static void Main()
    {
        // Fixed data so outputs are exact
        int[] nums = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        string[] words1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
        string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };

        var products = new List<Product>
        {
            new() { Id = 1, Name = "Chai", Category = "Beverages", Price = 18m, Stock = 39 },
            new() { Id = 2, Name = "Chang", Category = "Beverages", Price = 19m, Stock = 17 },
            new() { Id = 3, Name = "Aniseed Syrup", Category = "Condiments", Price = 10m, Stock = 0 },
            new() { Id = 4, Name = "Chef Anton's Cajun", Category = "Condiments", Price = 22m, Stock = 53 },
            new() { Id = 5, Name = "Ikura", Category = "Seafood", Price = 31m, Stock = 20 },
        };

        var customers = new List<Customer>
        {
            new() {
                Id = "ALFKI", Name = "Alfreds Futterkiste",
                Orders = new() {
                    new() { Id = 10643, Date = new DateTime(1997, 8, 25), Total = 442.00m },
                    new() { Id = 11011, Date = new DateTime(1998, 4, 9), Total = 933.50m },
                }
            },
            new() {
                Id = "ANATR", Name = "Ana Trujillo",
                Orders = new() {
                    new() { Id = 10308, Date = new DateTime(1996, 9, 18), Total = 88.80m },
                    new() { Id = 10926, Date = new DateTime(1998, 3, 4), Total = 514.40m },
                }
            }
        };

        // -------------------------------
        // Element Operators
        // -------------------------------
        #region Element Q1: First product out of stock
        var firstOut = products.First(p => p.Stock == 0);
        Console.WriteLine(firstOut.Name); //  Aniseed syrp
        #endregion

        #region Element Q2: First product with price > 30 (or default)
        var over30 = products.FirstOrDefault(p => p.Price > 30m);
        Console.WriteLine(over30?.Name ?? "None"); //  ikura
        #endregion

        #region Element Q3: Second number > 5
        var secondGt5 = nums.Where(n => n > 5).Skip(1).First();
        Console.WriteLine(secondGt5); //  8
        #endregion

        // -------------------------------
        // Aggregate Operators
        // -------------------------------
        #region Aggregate Q1: Count odd numbers
        Console.WriteLine(nums.Count(n => n % 2 == 1)); //  5
        #endregion

        #region Aggregate Q2: Orders count per customer
        customers.ForEach(c => Console.WriteLine($"{c.Name}: {c.Orders.Count}"));
 
        #endregion

        #region Aggregate Q3: Product count per category
        products
            .GroupBy(p => p.Category)
            .Select(g => new { Cat = g.Key, Cnt = g.Count() })
            .ToList()
            .ForEach(x => Console.WriteLine($"{x.Cat}: {x.Cnt}"));
 
        #endregion

        #region Aggregate Q4: Sum of nums
        Console.WriteLine(nums.Sum()); //  45
        #endregion

        #region Aggregate Q5: Total stock per category
        products
            .GroupBy(p => p.Category)
            .Select(g => new { Cat = g.Key, Total = g.Sum(p => p.Stock) })
            .ToList()
            .ForEach(x => Console.WriteLine($"{x.Cat}: {x.Total}"));

        #endregion

        #region Aggregate Q6: Cheapest price per category
        products
            .GroupBy(p => p.Category)
            .Select(g => new { Cat = g.Key, MinPrice = g.Min(p => p.Price) })
            .ToList()
            .ForEach(x => Console.WriteLine($"{x.Cat}: {x.MinPrice}"));

        #endregion

        #region Aggregate Q7: Product(s) with cheapest price per category
        var cheapest = from p in products
                       group p by p.Category into cat
                       let minP = cat.Min(p => p.Price)
                       from p in cat
                       where p.Price == minP
                       select new { cat.Key, p.Name, p.Price };
        foreach (var x in cheapest)
            Console.WriteLine($"{x.Key}: {x.Name} {x.Price}");

        #endregion

        #region Aggregate Q8: Most expensive price per category
        products
            .GroupBy(p => p.Category)
            .Select(g => new { Cat = g.Key, MaxPrice = g.Max(p => p.Price) })
            .ToList()
            .ForEach(x => Console.WriteLine($"{x.Cat}: {x.MaxPrice}"));

        #endregion

        #region Aggregate Q9: Product(s) with most expensive price per category
        var priciest = from p in products
                       group p by p.Category into cat
                       let maxP = cat.Max(p => p.Price)
                       from p in cat
                       where p.Price == maxP
                       select new { cat.Key, p.Name, p.Price };
        foreach (var x in priciest)
            Console.WriteLine($"{x.Key}: {x.Name} {x.Price}");

        #endregion

        #region Aggregate Q10: Average price per category (rounded 2)
        products
            .GroupBy(p => p.Category)
            .Select(g => new { Cat = g.Key, Avg = Math.Round(g.Average(p => (double)p.Price), 2) })
            .ToList()
            .ForEach(x => Console.WriteLine($"{x.Cat}: {x.Avg}"));

        #endregion

        // -------------------------------
        // Ordering Operators
        // -------------------------------
        #region Ordering Q1: Products by name
        products.OrderBy(p => p.Name).ToList().ForEach(p => Console.WriteLine(p.Name));

        #endregion

        #region Ordering Q2: Case-insensitive words order
        words1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase).ToList().ForEach(Console.WriteLine);
 
        #endregion

        #region Ordering Q3: Products by stock (desc)
        products.OrderByDescending(p => p.Stock).ToList().ForEach(p => Console.WriteLine($"{p.Name} {p.Stock}"));

        #endregion

        #region Ordering Q4: Digits by length then alpha
        digits.OrderBy(s => s.Length).ThenBy(s => s).ToList().ForEach(Console.WriteLine);

        #endregion

        #region Ordering Q5: words1 by length then case-insensitive
        words1.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase).ToList().ForEach(Console.WriteLine);

        #endregion

        #region Ordering Q6: Products by category then price (desc)
        products.OrderBy(p => p.Category).ThenByDescending(p => p.Price)
                .ToList().ForEach(p => Console.WriteLine($"{p.Category} | {p.Name} | {p.Price}"));

        #endregion

        #region Ordering Q7: words1 by length then case-insensitive DESC
        words1.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase)
              .ToList().ForEach(Console.WriteLine);

        #endregion

        #region Ordering Q8: Digits whose 2nd letter is 'i', reversed from original
        digits.Where(s => s.Length >= 2 && s[1] == 'i').Reverse().ToList().ForEach(Console.WriteLine);
      
        #endregion

        // -------------------------------
        // Transformation Operators
        // -------------------------------
        #region Transform Q1: Only product names
        products.Select(p => p.Name).ToList().ForEach(Console.WriteLine);

        #endregion

        #region Transform Q2: Upper + lower for words2
        words2.Select(w => new { U = w.ToUpperInvariant(), L = w.ToLowerInvariant() })
              .ToList().ForEach(x => Console.WriteLine($"{x.U} | {x.L}"));

        #endregion

        #region Transform Q3: Select product fields (Price renamed)
        products.Select(p => new { p.Id, p.Name, p.Category, Price = p.Price })
                .ToList().ForEach(x => Console.WriteLine($"#{x.Id} {x.Name} {x.Category} {x.Price}"));

        #endregion

        #region Transform Q4: Value matches its index?
        nums.Select((v, i) => new { i, v, m = (v == i) })
            .ToList().ForEach(x => Console.WriteLine($"i={x.i} v={x.v} match={x.m}"));

        #endregion

        #region Transform Q5: All pairs (a,b) where a<b
        int[] A = { 0, 2, 4, 5, 6, 8, 9 };
        int[] B = { 1, 3, 5, 7, 8 };
        var pairs = from a in A from b in B where a < b select (a, b);
        foreach (var (a, b) in pairs) Console.WriteLine($"({a},{b})");

        #endregion

        #region Transform Q6: Orders with total < 500
        customers.SelectMany(c => c.Orders.Select(o => new { c.Name, o.Id, o.Total }))
                 .Where(x => x.Total < 500m)
                 .ToList().ForEach(x => Console.WriteLine($"{x.Name} #{x.Id} {x.Total}"));
   
        #endregion

        #region Transform Q7: Orders made in 1998 or later
        customers.SelectMany(c => c.Orders.Select(o => new { c.Name, o.Id, o.Date }))
                 .Where(x => x.Date.Year >= 1998)
                 .ToList().ForEach(x => Console.WriteLine($"{x.Name} #{x.Id} {x.Date:yyyy-MM-dd}"));

        #endregion
    }
}

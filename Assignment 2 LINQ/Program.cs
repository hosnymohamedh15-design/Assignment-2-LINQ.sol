using DemoG01.Data;
using static DemoG01.Data.ListGenerator;
using System.Collections;

namespace Assignment_2_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ - Element Operators

            #region 1
            // var firstOutOfStock = ProductList?
            //.FirstOrDefault(p => p.UnitsInStock == 0);
            // Console.WriteLine($"1 First product: {firstOutOfStock?.ProductName }"); 
            #endregion
            #region 2
            //var priceOver1000 = ProductList?
            //.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine($"2 First product price > 1000: {priceOver1000?.ProductName??"non" }");

            #endregion
            #region 3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var secondGreater5 = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine($"3 Second number > 5: {secondGreater5}"); 
            #endregion
            //LINQ - Aggregate Operators
            #region 1

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int oddCount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine($" Odd numbers count: {oddCount}"); 
            #endregion
            #region 2
            // var custOrders = CustomerList?
            //.Select(c => new { c.CustomerName, OrdersCount = c.Orders.Count() });
            // foreach (var c in custOrders)
            //     Console.WriteLine($" {c.CustomerName} - Orders: {c.OrdersCount}"); 
            #endregion
            #region 3
            //  var catProducts = ProductList?
            //.GroupBy(p => p.Category)
            //.Select(g => new { Category = g.Key, Count = g.Count() });
            //  foreach (var c in catProducts)
            //      Console.WriteLine($" {c.Category} - {c.Count} products"); 
            #endregion
            #region 4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int total = Arr.Sum();
            //Console.WriteLine($"Total  numbers: {total}"); 
            #endregion
            #region 5-9
            //string[] dict = System.IO.File.ReadAllLines("dictionary_english.txt");
            //Console.WriteLine($"5 Total chars: {dict.Sum(w => w.Length)}");
            //Console.WriteLine($"6 Shortest word length: {dict.Min(w => w.Length)}");
            //Console.WriteLine($"7 Longest word length: {dict.Max(w => w.Length)}");
            //Console.WriteLine($"8 Average word length: {dict.Average(w => w.Length)}"); 
            #endregion
            #region 9
            // var totalUnitsByCat = ProductList?
            //.GroupBy(p => p.Category)
            //.Select(g => new { g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
            // foreach (var g in totalUnitsByCat)
            //     Console.WriteLine($" {g.Key} {g.TotalUnits} "); 
            #endregion
            #region 10
            // var minPricePerCat =ProductList?
            //.GroupBy(p => p.Category)
            //.Select(g => new { g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            // foreach (var g in minPricePerCat)
            //     Console.WriteLine($" {g.Key}: cheapest {g.MinPrice:C}"); 
            #endregion
            #region 11

            //var cheapestProducts = from p in ProductList
            //                       group p by p.Category into g
            //                       let minPrice = g.Min(p => p.UnitPrice)
            //                       from p2 in g
            //                       where p2.UnitPrice == minPrice
            //                       select new { g.Key, p2.ProductName, p2.UnitPrice };
            //foreach (var p in cheapestProducts)
            //    Console.WriteLine($" {p.Key}: {p.ProductName} - {p.UnitPrice}"); 
            #endregion
            #region 12
            //var maxPricePerCat = ProductList?
            //    .GroupBy(p => p.Category)
            //    .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            //foreach (var g in maxPricePerCat)
            //    Console.WriteLine($" {g.Key}: expensive {g.MaxPrice}"); 
            #endregion
            #region 13
            //var expensiveProducts = from p in ProductList
            //                        group p by p.Category into g
            //                        let maxPrice = g.Max(p => p.UnitPrice)
            //                        from p2 in g
            //                        where p2.UnitPrice == maxPrice
            //                        select new { g.Key, p2.ProductName, p2.UnitPrice };
            //foreach (var p in expensiveProducts)
            //    Console.WriteLine($" {p.Key}: {p.ProductName}  {p.UnitPrice}"); 
            #endregion
            #region 14

            //var avgPricePerCat = ProductList?
            //    .GroupBy(p => p.Category)
            //    .Select(g => new { g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            //foreach (var g in avgPricePerCat)
            //    Console.WriteLine($" {g.Key}: average {g.AvgPrice}"); 
            #endregion
            //LINQ - Set Operators

            #region 1
            //var uniqueCategories = ProductList?
            //    .Select(p => p.Category)
            //    .Distinct();
            //Console.WriteLine( string.Join(", ", uniqueCategories)); 
            #endregion

            #region 2-5
            //var prodLetters = ProductList?.Select(p => p.ProductName?[0]);
            //var custLetters = CustomerList?.Select(c => c.CustomerName?[0]);
            //var uniqueLetters = prodLetters?.Union(custLetters);
            //Console.WriteLine( string.Join(", ", uniqueLetters)); 



            //var commonLetters = prodLetters?.Intersect(custLetters);
            //Console.WriteLine( string.Join(", ", commonLetters));


            //var prodOnlyLetters = prodLetters.Except(custLetters);
            //Console.WriteLine( string.Join(", ", prodOnlyLetters));
            #endregion
            //LINQ - Partitioning Operators

            #region 1
            //var first3Orders = CustomerList?
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders)
            //    .Take(3);
            //foreach (var o in first3Orders)
            //    Console.WriteLine($"Order {o.OrderID} - {o.OrderDate}") 
            #endregion;


            #region 2
            //var skip2Orders = CustomerList?
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders)
            //    .Skip(2);
            //foreach (var o in skip2Orders)
            //    Console.WriteLine($" Order {o.OrderID}"); 
            #endregion

            #region 3-5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //var untilLessThanIndex = numbers
            //    .TakeWhile((n, i) => n >= i);
            //Console.WriteLine( string.Join(", ", untilLessThanIndex));


            //var fromFirstDiv3 = numbers.SkipWhile(n => n % 3 != 0);
            //Console.WriteLine( string.Join(", ", fromFirstDiv3));


            //var fromFirstLessThanPos = numbers.SkipWhile((n, i) => n >= i);
            //Console.WriteLine( string.Join(",", fromFirstLessThanPos));

            #endregion

            //LINQ - Quantifiers
            #region 1

            //string[] dict = System.IO.File.ReadAllLines("dictionary_english.txt");
            //bool hasEi = dict.Any(w => w.Contains("ei"));
            //Console.WriteLine($" Any word contains 'ei': {hasEi}"); 
            #endregion
            #region 2
            //var someOutOfStock =ProductList?
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.Any(p => p.UnitsInStock == 0));
            //foreach (var g in someOutOfStock)
            //    Console.WriteLine($" C out of stock: {g.Key}"); 
            #endregion
            #region 3
            //var allInStock =ProductList?
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.All(p => p.UnitsInStock > 0));
            //foreach (var g in allInStock)
            //    Console.WriteLine($" all in stock: {g.Key}"); 
            #endregion
            //LINQ – Grouping Operators

            #region 1
            //List<int> numList = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var groupByRemainder = numList.GroupBy(n => n % 5);
            //foreach (var g in groupByRemainder)
            //{
            //    Console.WriteLine($" {g.Key}: {string.Join(", ", g)}");
            //} 
            #endregion


            #region 2
            //string[] dict = System.IO.File.ReadAllLines("dictionary_english.txt");

            //var groupByFirstLetter = dict.GroupBy(w => w[0]);
            //foreach (var g in groupByFirstLetter.Take(5))
            //    Console.WriteLine($"Letter {g.Key}: {g.Count()} words");

            #endregion

            #region 3
            //string[] arr = { "from", "salt", "earn", "last", "near", "form" };
            //var groupByChars = arr
            //    .GroupBy(w => String.Concat(w.OrderBy(c => c)))
            //    .Select(g => new {  g.Key , Words = g.ToList() });
            //foreach (var g in groupByChars)
            //    Console.WriteLine($" {g.Key} => {string.Join(", ", g.Words)}"); 
            #endregion




        }
    }
}

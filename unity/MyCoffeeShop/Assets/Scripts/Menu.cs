using System.Globalization;
using System.Linq;
using UnityEngine;

// The drink menu: chalk board rows, the cups.glb parts BaristaStation serves, and order/daily-budget rules.
public static class Menu
{
    public struct Recipe
    {
        public string name;
        public int price;       // IDR
        public bool milk;       // needs the pitcher step
        public string[] cup;    // cups.glb parts placed on the serve spot
    }

    // One order line: a recipe and its cup count.
    public struct Line { public int recipe, qty; }

    public static readonly Recipe[] Recipes =
    {
        new Recipe { name = "Espresso", price = 18000, milk = false,
            cup = new[] { "demitasse", "demitasse_saucer", "demitasse_coffee", "demitasse_crema" } },
        new Recipe { name = "Kopi Susu Gula Aren", price = 25000, milk = true,
            cup = new[] { "latte_glass", "latte_milk", "latte_coffee" } },
        new Recipe { name = "Cappuccino", price = 28000, milk = true,
            cup = new[] { "cappuccino_cup", "cappuccino_saucer", "cappuccino_coffee", "cappuccino_foam" } },
        new Recipe { name = "Caffè Latte", price = 30000, milk = true,
            cup = new[] { "latte_glass", "latte_milk", "latte_coffee", "latte_foam" } },
    };

    public static int Price(Line[] order) => order.Sum(l => Recipes[l.recipe].price * l.qty);
    public static int Cups(Line[] order) => order.Sum(l => l.qty);
    public static string Text(Line[] order) => string.Join("\n", order.Select(l => $"{l.qty}x {Recipes[l.recipe].name}"));

    static Line[] Single() => new[] { new Line { recipe = Random.Range(0, Recipes.Length), qty = 1 } };

    // A bigger order: 2-3 distinct recipes, 3-4 cups in total (each at least 1).
    public static Line[] Multi()
    {
        int k = Random.Range(2, 4), cups = Random.Range(3, 5);
        var o = Enumerable.Range(0, Recipes.Length).OrderBy(_ => Random.value).Take(k)
            .Select(r => new Line { recipe = r, qty = 1 }).ToArray();
        for (int i = k; i < cups; i++)
        {
            o[Random.Range(0, k)].qty++;
        }
        return o;
    }

    // A day's orders: 20-30 customers, 3-5 of them Multi and the rest one cup, shuffled; rerolled until sales land in
    // minSales..maxSales. ~22 % of rolls fit 500K-800K, so a day mostly has 20-24 customers (30 never fit 800K).
    // Tips: none for now; dynamic tips are the next feature.
    public static Line[][] DayOrders(int minSales, int maxSales)
    {
        while (true)
        {
            int n = Random.Range(20, 31), k = Random.Range(3, 6);
            var d = Enumerable.Range(0, n).Select(i => i < k ? Multi() : Single()).OrderBy(_ => Random.value).ToArray();
            int s = d.Sum(o => Price(o));
            if (s >= minSales && s <= maxSales)
            {
                return d;
            }
        }
    }

    // 25000 -> "25.000" (Indonesian thousands separator).
    public static string Rp(int n) => n.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
}

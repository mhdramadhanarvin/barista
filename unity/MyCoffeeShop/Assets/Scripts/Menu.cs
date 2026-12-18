using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// The drink menu: chalk board rows, the cups.glb parts BaristaStation serves, and order/tip/daily-budget rules.
public static class Menu
{
    public struct Recipe
    {
        public string name;
        public int price;       // IDR
        public bool milk;       // needs the pitcher step
        public string[] cup;    // cups.glb parts placed on the serve spot
    }

    // One order line: a recipe and its cup count. An order is 1-2 distinct recipes, 1-3 cups each.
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

    public static Line[] RandomOrder() => Enumerable.Range(0, Recipes.Length).OrderBy(_ => Random.value)
        .Take(Random.Range(1, 3)).Select(r => new Line { recipe = r, qty = Random.Range(1, 4) }).ToArray();
    public static int Price(Line[] order) => order.Sum(l => Recipes[l.recipe].price * l.qty);
    public static int Cups(Line[] order) => order.Sum(l => l.qty);
    public static string Text(Line[] order) => string.Join("\n", order.Select(l => $"{l.qty}x {Recipes[l.recipe].name}"));

    // A day's orders: roll until sales reach minSales. One order is at most 174K (2 drinks x 3 cups), so the total
    // stays under minSales + 174K (400K -> under 574K, about 5-7 customers). Tips come on top.
    public static Line[][] DayOrders(int minSales)
    {
        var orders = new List<Line[]>();
        for (int total = 0; total < minSales; total += Price(orders[orders.Count - 1]))
        {
            orders.Add(RandomOrder());
        }
        return orders.ToArray();
    }

    // 25000 -> "25.000" (Indonesian thousands separator).
    public static string Rp(int n) => n.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');

    // Up to 20 % of the price, scaled by the patience left (0..1), rounded to Rp 1.000.
    public static int Tip(int price, float patience) => Mathf.RoundToInt(price * 0.2f * Mathf.Clamp01(patience) / 1000f) * 1000;
}

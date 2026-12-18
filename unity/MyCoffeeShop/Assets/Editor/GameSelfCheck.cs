using System;
using System.Linq;
using UnityEngine;

// Asserts the pure game rules: tip, Rp format, save round trip, recipes, orders, daily budget, arrivals, clock. Batchmode:
//   Unity -batchmode -nographics -quit -projectPath . -executeMethod GameSelfCheck.Run
public static class GameSelfCheck
{
    public static void Run()
    {
        Check(Menu.Tip(25000, 1) == 5000, "Tip(25000, 1) == 5000");
        Check(Menu.Tip(28000, 0.5f) == 3000, "Tip(28000, 0.5) == 3000");
        Check(Menu.Tip(18000, 0) == 0, "Tip(18000, 0) == 0");
        Check(Menu.Tip(18000, 1) == 4000, "Tip(18000, 1) == 4000");
        Check(Menu.Tip(30000, 2) == 6000, "Tip clamps patience to 1");
        Check(Menu.Rp(25000) == "25.000", "Rp(25000)");
        Check(Menu.Rp(1234567) == "1.234.567", "Rp(1234567)");
        Check(Menu.Rp(0) == "0", "Rp(0)");
        var back = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(new SaveData { day = 3, money = 125000 }));
        Check(back.day == 3 && back.money == 125000, "SaveData JSON round trip");
        Check(Menu.Recipes.Length == 4 && Menu.Recipes.Count(r => !r.milk) == 1 && !Menu.Recipes[0].milk, "4 recipes, only Espresso without milk");
        Check(DayManager.Clock(540) == "9:00 AM", "Clock(540)");
        Check(DayManager.Clock(720) == "12:00 PM", "Clock(720)");
        Check(DayManager.Clock(780) == "1:00 PM", "Clock(780)");
        Check(DayManager.Clock(1260) == "9:00 PM", "Clock(1260)");
        for (int i = 0; i < 1000; i++)
        {
            var o = Menu.RandomOrder();
            Check(o.Length >= 1 && o.Length <= 2 && o.All(l => l.qty >= 1 && l.qty <= 3)
                && o.Select(l => l.recipe).Distinct().Count() == o.Length, "RandomOrder: 1-2 distinct drinks, 1-3 cups");
        }
        var two = new[] { new Menu.Line { recipe = 0, qty = 2 }, new Menu.Line { recipe = 2, qty = 1 } };
        Check(Menu.Price(two) == 64000 && Menu.Cups(two) == 3 && Menu.Text(two) == "2x Espresso\n1x Cappuccino", "order price/cups/text");
        for (int i = 0; i < 1000; i++)
        {
            var d = Menu.DayOrders(400000);
            int sales = d.Sum(o => Menu.Price(o));
            Check(sales >= 400000 && sales < 574000, "DayOrders: sales 400K-574K");
            var at = CustomerSpawner.Arrivals(d.Length);
            Check(at.Length == d.Length && at.All(m => m >= 540 && m < 1200) && at.SequenceEqual(at.OrderBy(m => m)),
                "Arrivals: one per order, sorted, 09:00-20:00");
        }
        Debug.Log("GameSelfCheck: OK");
    }

    static void Check(bool ok, string what)
    {
        if (!ok) throw new Exception($"GameSelfCheck failed: {what}");
    }
}

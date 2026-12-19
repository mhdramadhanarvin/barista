using System;
using System.Linq;
using UnityEngine;

// Asserts the pure game rules: Rp format, save round trip, recipes, orders, daily budget, arrivals, clock. Batchmode:
//   Unity -batchmode -nographics -quit -projectPath . -executeMethod GameSelfCheck.Run
public static class GameSelfCheck
{
    public static void Run()
    {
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
            var o = Menu.Multi();
            Check(o.Length >= 2 && o.Length <= 3 && Menu.Cups(o) >= 3 && Menu.Cups(o) <= 4 && o.All(l => l.qty >= 1)
                && o.Select(l => l.recipe).Distinct().Count() == o.Length, "Multi: 2-3 distinct drinks, 3-4 cups");
        }
        Check(UiTheme.Ease(0) == 0 && UiTheme.Ease(1) == 1 && UiTheme.Ease(.5f) > .5f, "Ease out");
        var two = new[] { new Menu.Line { recipe = 0, qty = 2 }, new Menu.Line { recipe = 2, qty = 1 } };
        Check(Menu.Price(two) == 64000 && Menu.Cups(two) == 3 && Menu.Text(two) == "2x Espresso\n1x Cappuccino", "order price/cups/text");
        for (int i = 0; i < 1000; i++)
        {
            var d = Menu.DayOrders(500000, 800000);
            int sales = d.Sum(o => Menu.Price(o));
            int multi = d.Count(o => o.Length > 1);
            Check(d.Length >= 20 && d.Length <= 30 && multi >= 3 && multi <= 5 && d.All(o => o.Length > 1 || Menu.Cups(o) == 1),
                "DayOrders: 20-30 customers, 3-5 multi, rest one cup");
            Check(sales >= 500000 && sales <= 800000, "DayOrders: sales 500K-800K");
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

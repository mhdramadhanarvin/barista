using System;
using System.Linq;
using UnityEngine;

// Asserts the pure game rules: tip, Rp format, save round trip, recipes. Batchmode:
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
        Debug.Log("GameSelfCheck: OK");
    }

    static void Check(bool ok, string what)
    {
        if (!ok) throw new Exception($"GameSelfCheck failed: {what}");
    }
}

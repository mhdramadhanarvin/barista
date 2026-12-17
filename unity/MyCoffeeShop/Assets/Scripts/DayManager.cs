using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class SaveData
{
    public int day = 1;
    public int money;   // IDR
}

// The shop day: daySeconds of open time (CustomerSpawner only spawns while Open), then the summary once the last
// queued customer has left. Day number and money persist as PlayerPrefs JSON at the end of each day.
// ponytail: saves only at day end, so mid-day progress is lost on quit; add a save in OnApplicationPause if days get long.
public class DayManager : MonoBehaviour
{
    public float daySeconds = 180;
    public CustomerSpawner spawner;
    public BaristaStation station;
    public TMP_Text hud, summaryText;
    public GameObject summary;
    public Button nextDay;

    public bool Open { get; private set; }
    SaveData save;
    int served, missed, sales, tips;
    float left;

    void Awake()
    {
        nextDay.onClick.AddListener(StartDay);
    }

    void Start()
    {
        save = Load();
        StartDay();
    }

    static SaveData Load()
    {
        try
        {
            var s = PlayerPrefs.GetString("save", "");
            return s == "" ? new SaveData() : JsonUtility.FromJson<SaveData>(s) ?? new SaveData();
        }
        catch (Exception e)   // corrupt JSON: start fresh rather than soft-lock the game
        {
            Debug.LogWarning($"DayManager: unreadable save, starting fresh ({e.Message})");
            return new SaveData();
        }
    }

    void StartDay()
    {
        served = missed = sales = tips = 0;
        left = daySeconds;
        Open = true;
        summary.SetActive(false);
    }

    void Update()
    {
        if (Open && (left -= Time.deltaTime) <= 0)
        {
            left = 0;
            Open = false;
        }
        if (!Open && !summary.activeSelf && spawner.Empty)
        {
            EndDay();
        }
        int s = Mathf.CeilToInt(left);
        hud.text = $"Day {save.day}   {s / 60}:{s % 60:00}   Rp {Menu.Rp(save.money)}\n<size=70%>{station.Status}</size>";
    }

    public void Paid(int price, int tip)
    {
        served++;
        sales += price;
        tips += tip;
        save.money += price + tip;
    }

    public void Missed()
    {
        missed++;
    }

    void EndDay()
    {
        summaryText.text = $"Day {save.day} closed\n\nServed {served}   Missed {missed}\nSales Rp {Menu.Rp(sales)}\n"
            + $"Tips Rp {Menu.Rp(tips)}\n\nTotal Rp {Menu.Rp(save.money)}";
        save.day++;
        PlayerPrefs.SetString("save", JsonUtility.ToJson(save));
        PlayerPrefs.Save();
        summary.SetActive(true);
    }
}

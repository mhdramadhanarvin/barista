using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class SaveData
{
    public int day = 1;
    public int money;   // IDR
}

// The shop day: daySeconds (5 real minutes) of open time = 09:00-21:00 on the HUD clock (10-minute steps;
// CustomerSpawner only spawns while Open), then the summary once the last queued customer has left. Day number and money persist as PlayerPrefs JSON at the end of
// each day; also drives the day/night lighting.
// ponytail: saves only at day end, so mid-day progress is lost on quit; add a save in OnApplicationPause if days get long.
[RequireComponent(typeof(AudioSource))]
public class DayManager : MonoBehaviour
{
    public float daySeconds = 300;   // real seconds for 09:00-21:00 (2.4 game minutes per second)
    public CustomerSpawner spawner;
    public BaristaStation station;
    public TMP_Text dayText, timeText, moneyText, actionTitle, actionStep, summaryTitle, salesText, servedText, missedText, totalText;
    public Image actionAccent;
    public UiPop actionPop;
    public GameObject pipRow;
    public Image[] pips;
    public RectTransform safe;
    string shownStatus;
    public GameObject summary;
    public Button nextDay;
    public Light sun;
    public Light[] windowSuns;   // window spots, follow the sun
    public Light[] lamps;   // every other light: bar spots, pendants
    public Renderer[] skies;   // outdoor backdrops behind the windows: day -> sunset -> night
    public Renderer[] sunFx;   // faked sun shaft, floor patch, dust: fade out with the sun
    public AudioClip payClip, clickClip;
    float sunBase;
    float[] windowBase;
    float[] lampBase;
    Color sunColor;
    Color[] skyBase, fxBase;
    Color windowColor;
    MaterialPropertyBlock mpb;
    AudioSource audioSrc;

    public bool Open { get; private set; }
    // Game minute of the day: 540 (09:00) at opening, 1260 (21:00) at closing.
    public float Minute => 540 + (daySeconds - left) / daySeconds * 720;
    SaveData save;
    int served, missed, sales;
    float left;
    Rect safeRect;

    void Awake()
    {
        audioSrc = GetComponent<AudioSource>();
        nextDay.onClick.AddListener(() => audioSrc.PlayOneShot(clickClip));
        nextDay.onClick.AddListener(StartDay);
    }

    void Start()
    {
        sunBase = sun.intensity;
        sunColor = sun.color;
        windowBase = System.Array.ConvertAll(windowSuns, l => l.intensity);
        lampBase = System.Array.ConvertAll(lamps, l => l.intensity);
        windowColor = windowSuns[0].color;
        skyBase = System.Array.ConvertAll(skies, r => r.sharedMaterial.GetColor("_BaseColor"));
        fxBase = System.Array.ConvertAll(sunFx, r => r.sharedMaterial.GetColor("_BaseColor"));
        mpb = new MaterialPropertyBlock();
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
        served = missed = sales = 0;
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
        SetLight(Minute / 60f);
        dayText.text = save.day.ToString();
        timeText.text = Open ? Clock((int)Minute / 10 * 10) : "Closed";
        moneyText.text = "Rp " + Menu.Rp(save.money);
        var area = Screen.safeArea;
        if (safe != null && area != safeRect)
        {
            safeRect = area;
            var screen = new Vector2(Screen.width, Screen.height);
            safe.anchorMin = area.position / screen;
            safe.anchorMax = (area.position + area.size) / screen;
        }
        pipRow.SetActive(station.HasOrder);
        pips[1].transform.parent.gameObject.SetActive(station.HasMilk);
        int stage = station.Stage;
        var pending = new Color(UiTheme.Cream.r, UiTheme.Cream.g, UiTheme.Cream.b, 0.35f);
        for (int i = 0; i < pips.Length; i++)
        {
            pips[i].color = i < stage ? UiTheme.Leaf : i == stage ? UiTheme.Brass : pending;
        }
        actionAccent.enabled = station.NeedsTap;
        if (station.Status != shownStatus)
        {
            shownStatus = station.Status;
            int sep = shownStatus.IndexOf(": ");
            string title = sep >= 0 ? shownStatus.Substring(0, sep) : shownStatus;
            string step = sep >= 0 ? shownStatus.Substring(sep + 2) : "";
            if (step.Length > 0) step = char.ToUpper(step[0]) + step.Substring(1);
            actionTitle.text = title;
            actionStep.text = step;
            actionStep.gameObject.SetActive(step != "");
            actionPop.Play();
        }
    }

    public void Paid(int price)
    {
        served++;
        sales += price;
        save.money += price;
        audioSrc.PlayOneShot(payClip);
    }

    public void Missed()
    {
        missed++;
    }

    // 540 -> "9:00 AM", 720 -> "12:00 PM", 1260 -> "9:00 PM".
    public static string Clock(int minutes)
    {
        int h = minutes / 60 % 24, m = minutes % 60;
        return $"{(h + 11) % 12 + 1}:{m:00} {(h < 12 ? "AM" : "PM")}";
    }

    // Full sun until 14:00, warm low dusk by 19:30, then night; the window sky goes sunset orange then navy and the faked sun beams fade out; bar lamps ramp up 16:00-19:00.
    void SetLight(float hour)
    {
        var warm = new Color(1f, 0.55f, 0.3f);
        float dusk = Mathf.InverseLerp(14f, 19.5f, hour);
        float sunK = 1 - 0.9f * dusk;
        sun.intensity = sunBase * sunK;
        sun.color = Color.Lerp(sunColor, warm, Mathf.InverseLerp(14f, 18.5f, hour));
        sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(50, 15, dusk), 160, 0);
        for (int i = 0; i < windowSuns.Length; i++)
        {
            windowSuns[i].intensity = windowBase[i] * (1 - dusk);   // no sun through the glass at night
            windowSuns[i].color = Color.Lerp(windowColor, warm, Mathf.InverseLerp(14f, 18.5f, hour));
        }
        // Property blocks, not material edits: the shared backdrop/beam materials stay as authored.
        var sky = Color.Lerp(Color.Lerp(Color.white, new Color(1f, 0.6f, 0.35f), Mathf.InverseLerp(15.5f, 18.5f, hour)),
            new Color(0.05f, 0.07f, 0.16f), Mathf.InverseLerp(18.5f, 19.5f, hour));
        for (int i = 0; i < skies.Length; i++)
        {
            Tint(skies[i], skyBase[i] * sky);
        }
        for (int i = 0; i < sunFx.Length; i++)
        {
            Tint(sunFx[i], fxBase[i] * (1 - dusk));
        }
        RenderSettings.ambientIntensity = Mathf.Lerp(0.8f, 0.35f, dusk);
        float lampK = Mathf.Lerp(1, 1.8f, Mathf.InverseLerp(16f, 19f, hour));
        for (int i = 0; i < lamps.Length; i++)
        {
            lamps[i].intensity = lampBase[i] * lampK;
        }
    }

    void Tint(Renderer r, Color c)
    {
        r.GetPropertyBlock(mpb);
        mpb.SetColor("_BaseColor", c);
        r.SetPropertyBlock(mpb);
    }

    void EndDay()
    {
        summaryTitle.text = $"Day {save.day} closed";
        salesText.text = "Rp " + Menu.Rp(sales);
        servedText.text = served.ToString();
        missedText.text = missed.ToString();
        totalText.text = "Rp " + Menu.Rp(save.money);
        int salesToday = sales, tillBefore = save.money - sales, tillAfter = save.money;
        save.day++;
        PlayerPrefs.SetString("save", JsonUtility.ToJson(save));
        PlayerPrefs.Save();
        summary.SetActive(true);
        StartCoroutine(Count(salesText, 0, salesToday));
        StartCoroutine(Count(totalText, tillBefore, tillAfter));
    }

    // Unscaled count-up; UI motion ignores debug time scale. Ends on the exact value.
    IEnumerator Count(TMP_Text t, int a, int b)
    {
        const float seconds = 0.6f;
        for (float elapsed = 0; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
        {
            t.text = "Rp " + Menu.Rp(Mathf.RoundToInt(Mathf.Lerp(a, b, UiTheme.Ease(elapsed / seconds))));
            yield return null;
        }
        t.text = "Rp " + Menu.Rp(b);
    }
}

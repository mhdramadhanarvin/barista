using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Dev tools, bottom-left: a DEBUG toggle that pauses planned arrivals, a Spawn button for the next planned customer,
// and 1x/2x/3x/5x time scale. The toggle shows only when showToggle is ticked (GameUI inspector) or the player/editor
// runs with -debugTools. Off again = arrivals resume at 1x.
public class DebugPanel : MonoBehaviour
{
    public bool showToggle;
    public CustomerSpawner spawner;
    public Button toggle, spawn;
    public Button[] speeds;    // 1x, 2x, 3x, 5x
    public GameObject panel;   // spawn + speeds, visible while on
    static readonly float[] Scales = { 1, 2, 3, 5 };
    TMP_Text toggleLabel, spawnLabel;

    void Awake()
    {
        toggle.gameObject.SetActive(showToggle || Environment.GetCommandLineArgs().Contains("-debugTools"));
        toggleLabel = toggle.GetComponentInChildren<TMP_Text>(true);
        spawnLabel = spawn.GetComponentInChildren<TMP_Text>(true);
        toggle.onClick.AddListener(() => Set(!panel.activeSelf));
        spawn.onClick.AddListener(spawner.SpawnNow);
        for (int i = 0; i < speeds.Length; i++)
        {
            float s = Scales[i];
            speeds[i].onClick.AddListener(() => Time.timeScale = s);
        }
        Set(false);
    }

    void Set(bool on)
    {
        panel.SetActive(on);
        spawner.manual = on;
        Time.timeScale = 1;
    }

    void Update()
    {
        toggleLabel.text = panel.activeSelf ? $"DEBUG {Time.timeScale}x" : "DEBUG";
        if (panel.activeSelf)
        {
            spawnLabel.text = $"Spawn ({spawner.Left} left)";
        }
    }
}

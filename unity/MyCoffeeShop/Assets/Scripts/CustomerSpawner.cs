using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Customer loop: while the day is open, spawn off-screen outside the door, walk in, queue along the left wall, order a
// random Menu recipe at the till and wait up to patienceSeconds for BaristaStation to serve it (paid + tip scaled by
// the patience left, else missed), then walk back out and despawn. line[0] stands at orderPoint, line[i] at
// queueSlots[i - 1]; whoever leaves line[0] moves everyone up one spot (FIFO).
// Route points are scene Transforms (built by ShopSceneBuilder) so they can be dragged in the editor; orderPoint's Y
// rotation is the facing yaw.
// ponytail: no avoidance, entering and leaving customers can brush past each other near the door; add
// per-segment reservations when the crossing shows.
public class CustomerSpawner : MonoBehaviour
{
    public CustomerWalker template;          // inactive in the scene
    public Transform[] entryPath;            // outside -> door -> queue-lane head
    public Transform[] queueSlots;           // [0] nearest the till
    public Transform orderPoint;
    public Transform[] exitPath;             // order point -> door -> outside
    public BaristaStation station;
    public DayManager day;
    public TMP_FontAsset font;               // order bubble
    public Vector2 spawnSeconds = new Vector2(1f, 6f);
    public float patienceSeconds = 40;
    readonly List<CustomerWalker> line = new List<CustomerWalker>();
    int spawned;
    public bool Empty => line.Count == 0;
    IEnumerator Start() { while (true) { yield return new WaitForSeconds(Random.Range(spawnSeconds.x, spawnSeconds.y)); if (day.Open && line.Count < queueSlots.Length + 1) { StartCoroutine(Visit(++spawned)); } } }
    IEnumerator Visit(int id)
    {
        var c = Instantiate(template, entryPath[0].position, Quaternion.LookRotation(Vector3.back), transform);
        c.name = $"Customer_{id}"; c.gameObject.SetActive(true); line.Add(c);
        for (int i = 1; i < entryPath.Length; i++) { yield return c.WalkTo(entryPath[i].position); }
        for (int at = -1; at != 0;)
        {
            int spot = line.IndexOf(c);
            if (spot == at) { yield return null; continue; }
            if (spot == 0) { yield return c.WalkTo(queueSlots[0].position); yield return c.WalkTo(orderPoint.position); }
            else { yield return c.WalkTo(queueSlots[spot - 1].position); }
            at = spot;
        }
        yield return c.Face(orderPoint.eulerAngles.y);
        int r = Random.Range(0, Menu.Recipes.Length);
        var recipe = Menu.Recipes[r];
        Debug.Log($"CustomerSpawner: #{id} orders {recipe.name}, line {line.Count}");
        station.Take(r);
        var bubble = Bubble(c.transform);
        float t = 0;
        for (; !station.Served && t < patienceSeconds; t += Time.deltaTime)
        {
            float left = 1 - t / patienceSeconds;
            bubble.transform.rotation = Camera.main.transform.rotation;   // billboard
            bubble.text = $"{recipe.name}\n{new string('|', Mathf.CeilToInt(left * 20))}";
            bubble.color = Color.Lerp(Color.red, Color.green, left);
            yield return null;
        }
        bool served = station.Served;
        if (served) { day.Paid(recipe.price, Menu.Tip(recipe.price, 1 - t / patienceSeconds)); } else { day.Missed(); }
        station.Clear();
        Destroy(bubble.gameObject);
        line.Remove(c);
        foreach (var p in exitPath) { yield return c.WalkTo(p.position); }
        Debug.Log($"CustomerSpawner: #{id} {(served ? "served" : "missed")}, left");
        Destroy(c.gameObject);
    }
    // Order bubble above the head: drink name + patience bar, coloured red..green by patience left.
    TextMeshPro Bubble(Transform parent)
    {
        var go = new GameObject("OrderBubble", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0, 2.15f, 0);
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.font = font;
        tmp.rectTransform.sizeDelta = new Vector2(1.4f, 0.5f);
        tmp.enableAutoSizing = true; tmp.fontSizeMin = 0.5f; tmp.fontSizeMax = 3f;
        tmp.alignment = TextAlignmentOptions.Center;
        return tmp;
    }
}

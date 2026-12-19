using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Customer loop: spawn the day's budgeted orders at peak-weighted times outside, walk in, queue along the left wall,
// order (mostly 1 cup; a few 2-3 drinks), then leave. Over the head: nothing while walking in, patience ring in the queue, ring + order at the till.
// Queue patience drains only while standing in line; at the till a patience ring drains while BaristaStation serves.
// line[0] stands at orderPoint, line[i] at queueSlots[i - 1]; whoever leaves line[0] moves everyone up one spot (FIFO).
// Route points are scene Transforms (built by ShopSceneBuilder) so they can be dragged in the editor; orderPoint's Y
// rotation is the facing yaw.
// ponytail: no avoidance, entering and leaving customers can brush past each other near the door; add
// per-segment reservations when the crossing shows.
// DebugPanel can pause the planned arrivals (manual) and spawn them one by one (SpawnNow).
public class CustomerSpawner : MonoBehaviour
{
    public CustomerWalker template;          // inactive in the scene
    public GameObject patienceTemplate;      // inactive world-space ring + order label
    public Transform[] entryPath;            // outside -> door -> queue-lane head
    public Transform[] queueSlots;           // [0] nearest the till
    public Transform orderPoint;
    public Transform[] exitPath;             // order point -> door -> outside
    public BaristaStation station;
    public DayManager day;
    public int minSales = 500000, maxSales = 800000;   // daily sales window (Menu.DayOrders)
    // Relative arrivals per opening hour 09..20: breakfast, lunch, afternoon nongkrong, after work; none in the last
    // hour so the queue drains before closing.
    static readonly int[] PeakWeights = { 3, 2, 2, 3, 3, 2, 2, 3, 2, 2, 1, 0 };
    public Vector2 queuePatience = new Vector2(45f, 75f);                 // s, random per customer, ticks while queued
    public float patienceBase = 20, patiencePerDrink = 12, patiencePerCup = 3;   // s at the till
    readonly List<CustomerWalker> line = new List<CustomerWalker>();
    int spawned;
    public bool manual;   // DebugPanel: auto arrivals wait; SpawnNow() lets the next planned customer in
    Menu.Line[][] orders = new Menu.Line[0][];
    int next;
    public int Left => orders.Length - next;   // planned customers not yet spawned today
    bool Room => line.Count < queueSlots.Length + 1;
    public bool Empty => line.Count == 0;

    // Each day: roll the day's orders, draw their arrival minutes, spawn each when the clock reaches it (and the line
    // has room). Customers not yet spawned at closing are dropped.
    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitUntil(() => day.Open);
            orders = Menu.DayOrders(minSales, maxSales);
            next = 0;
            var at = Arrivals(orders.Length);
            Debug.Log($"CustomerSpawner: day plan {orders.Length} customers, Rp {Menu.Rp(orders.Sum(o => Menu.Price(o)))}, at {string.Join(" ", at.Select(m => DayManager.Clock(m)))}");
            while (true)
            {
                // next can jump ahead while waiting (SpawnNow), so re-check it before indexing at[].
                yield return new WaitUntil(() => !day.Open || next >= orders.Length || !manual && day.Minute >= at[next] && Room);
                if (!day.Open || next >= orders.Length)
                {
                    break;
                }
                SpawnNext();
            }
            yield return new WaitUntil(() => !day.Open);
        }
    }

    void SpawnNext() => StartCoroutine(Visit(++spawned, orders[next++]));

    // Debug: the next planned order walks in now (ignores its arrival time); no-op when closed, planned out or the line is full.
    public void SpawnNow()
    {
        if (day.Open && next < orders.Length && Room)
        {
            SpawnNext();
        }
    }

    // n arrival times (game minutes, sorted): hour drawn by PeakWeights, minute uniform within it.
    public static int[] Arrivals(int n)
    {
        int total = PeakWeights.Sum();
        return Enumerable.Range(0, n).Select(_ =>
        {
            int r = Random.Range(0, total), h = 0;
            while ((r -= PeakWeights[h]) >= 0)
            {
                h++;
            }
            return 540 + h * 60 + Random.Range(0, 60);
        }).OrderBy(m => m).ToArray();
    }

    IEnumerator Visit(int id, Menu.Line[] order)
    {
        var c = Instantiate(template, entryPath[0].position, Quaternion.LookRotation(Vector3.back), transform);
        c.name = $"Customer_{id}";
        c.gameObject.SetActive(true);
        line.Add(c);
        var ui = Instantiate(patienceTemplate, c.transform);   // template is inactive: nothing shows while walking in
        ui.transform.localPosition = new Vector3(0, 2.15f, 0);
        var fill = ui.transform.Find("Fill").GetComponent<Image>();
        var panel = ui.transform.Find("OrderPanel").gameObject;
        panel.GetComponentInChildren<TMP_Text>(true).text =
            string.Join("\n", order.Select(l => $"<b>{l.qty}x</b>  {Menu.Recipes[l.recipe].name}"));
        panel.SetActive(false);   // queue: patience ring only
        float patience = Random.Range(queuePatience.x, queuePatience.y), t = 0;
        for (int i = 1; i < entryPath.Length; i++)
        {
            yield return c.WalkTo(entryPath[i].position);
        }
        ui.SetActive(true);
        bool gaveUp = false;
        for (int at = -1; at != 0;)
        {
            if (!Tick(fill, ref t, patience))
            {
                gaveUp = true;
                break;
            }
            int spot = line.IndexOf(c);
            if (spot == at)
            {
                yield return null;
                continue;
            }
            if (spot == 0)
            {
                yield return c.WalkTo(queueSlots[0].position);
                yield return c.WalkTo(orderPoint.position);
            }
            else
            {
                yield return c.WalkTo(queueSlots[spot - 1].position);
            }
            at = spot;
        }
        if (gaveUp)
        {
            day.Missed();
            line.Remove(c);
            Destroy(ui);
            Debug.Log($"CustomerSpawner: #{id} gave up in the queue");
            for (int i = entryPath.Length - 1; i >= 0; i--)
            {
                yield return c.WalkTo(entryPath[i].position);
            }
            Destroy(c.gameObject);
            yield break;
        }
        yield return c.Face(orderPoint.eulerAngles.y);
        panel.SetActive(true);   // face to face with the barista: ring + order
        Debug.Log($"CustomerSpawner: #{id} orders {Menu.Text(order).Replace('\n', ',')}, line {line.Count}");
        station.Take(order, c.transform);
        patience = patienceBase + patiencePerDrink * order.Length + patiencePerCup * Menu.Cups(order);
        t = 0;
        while (!station.Served && Tick(fill, ref t, patience))
        {
            yield return null;
        }
        bool served = station.Served;
        int price = Menu.Price(order);
        if (served)
        {
            yield return new WaitForSeconds(0.6f);   // let the service bell ring before the till
            day.Paid(price);
        }
        else
        {
            day.Missed();
        }
        station.Clear();
        Destroy(ui);
        line.Remove(c);
        foreach (var p in exitPath)
        {
            yield return c.WalkTo(p.position);
        }
        Debug.Log($"CustomerSpawner: #{id} {(served ? "served" : "missed")}, left");
        Destroy(c.gameObject);
    }

    bool Tick(Image fill, ref float t, float patience)
    {
        t += Time.deltaTime;
        float left = Mathf.Clamp01(1 - t / patience);
        fill.fillAmount = left;
        fill.color = left > 0.5f
            ? Color.Lerp(UiTheme.Brass, UiTheme.Leaf, (left - 0.5f) * 2f)
            : Color.Lerp(UiTheme.Rust, UiTheme.Brass, left * 2f);
        fill.transform.localScale = Vector3.one * (left < 0.25f ? 1f + 0.08f * Mathf.Abs(Mathf.Sin(Time.time * 6f)) : 1f);
        return left > 0;
    }
}

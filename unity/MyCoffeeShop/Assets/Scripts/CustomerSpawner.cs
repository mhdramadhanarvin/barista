using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// First customer loop: spawn off-screen outside the door, walk in, queue along the left wall, order at the till
// for orderSeconds, then walk back out and despawn. line[0] stands at orderPoint, line[i] at queueSlots[i - 1];
// whoever leaves line[0] moves everyone up one spot (FIFO).
// Route points are scene Transforms (Shop/Shell/Door/Entry_* and Shop/Bar/Till/Slot_*/OrderPoint/Exit_*) so
// they can be dragged in the editor; the spawner reads their positions at runtime. orderPoint's Y rotation
// is the facing yaw.
// ponytail: no avoidance, entering and leaving customers can brush past each other near the door; add
// per-segment reservations when the crossing shows.
public class CustomerSpawner : MonoBehaviour
{
    public CustomerWalker template;          // inactive in the scene
    public Transform[] entryPath;            // outside -> door -> queue-lane head
    public Transform[] queueSlots;           // [0] nearest the till
    public Transform orderPoint;
    public Transform[] exitPath;             // order point -> door -> outside
    public Vector2 spawnSeconds = new Vector2(1f, 6f);
    public Vector2 orderSeconds = new Vector2(3f, 7f);

    readonly List<CustomerWalker> line = new List<CustomerWalker>();
    int spawned;

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(spawnSeconds.x, spawnSeconds.y));
            if (line.Count < queueSlots.Length + 1)
            {
                StartCoroutine(Visit(++spawned));
            }
        }
    }

    IEnumerator Visit(int id)
    {
        var c = Instantiate(template, entryPath[0].position, Quaternion.LookRotation(Vector3.back), transform);
        c.name = $"Customer_{id}";
        c.gameObject.SetActive(true);
        line.Add(c);   // reserve a spot on arrival so later customers queue behind
        for (int i = 1; i < entryPath.Length; i++)
        {
            yield return c.WalkTo(entryPath[i].position);
        }
        for (int at = -1; at != 0;)
        {
            int spot = line.IndexOf(c);
            if (spot == at)
            {
                yield return null;
                continue;
            }
            if (spot == 0)
            {
                yield return c.WalkTo(queueSlots[0].position);   // stay in the lane, clear of the rope posts
                yield return c.WalkTo(orderPoint.position);
            }
            else
            {
                yield return c.WalkTo(queueSlots[spot - 1].position);
            }
            at = spot;
        }
        Debug.Log($"CustomerSpawner: #{id} ordering, line {line.Count}");
        yield return c.Face(orderPoint.eulerAngles.y);
        yield return new WaitForSeconds(Random.Range(orderSeconds.x, orderSeconds.y));
        line.Remove(c);
        foreach (var p in exitPath)
        {
            yield return c.WalkTo(p.position);
        }
        Debug.Log($"CustomerSpawner: #{id} left");
        Destroy(c.gameObject);
    }
}

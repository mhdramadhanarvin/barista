using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Tap-to-make station for the order at the till. Each order line (one drink, 1-3 cups) is one cycle: tap the espresso
// machine (brew timer), the milk pitcher if the recipe has milk (steam timer), then tap a cup on the ledge to serve all
// cups of that line. A bobbing "?" marks the next thing to tap. The barista faces the customer while the order is open,
// walks to each tool on tap and reaches for it. CustomerSpawner calls Take()/Clear() and polls Served.
// ponytail: timers start on the tap, not when the barista arrives; sync them if the walk ever outlasts the brew.
[RequireComponent(typeof(AudioSource))]
public class BaristaStation : MonoBehaviour
{
    public Collider machine, pitcher;
    public GameObject[] cups;                               // inactive templates on the serve spot, indexed like Menu.Recipes
    public TextMeshPro hint;                                // the "?" marker
    public Transform glow, ripple;                          // world-space ring under the tap target and tap ripple
    public CustomerWalker barista;
    public Transform idleAnchor, tillAnchor, brewAnchor, milkAnchor;   // Y rotation = facing yaw
    public float brewSeconds = 2, steamSeconds = 1.5f, cupGap = 0.09f;
    public AudioClip brewClip, steamClip, bellClip;

    public bool Served { get; private set; }
    public string Status { get; private set; } = Waiting;
    public bool NeedsTap => order != null && !Served && step is Step.Idle or Step.NeedMilk or Step.Ready;
    public bool HasOrder => order != null && !Served;
    public bool HasMilk => HasOrder && Current.milk;   // Served can leave line == order.Length, so guard first
    public int Stage => step switch { Step.Idle or Step.Brewing => 0, Step.NeedMilk or Step.Steaming => 1, _ => 2 };

    const string Waiting = "Waiting for customers";
    enum Step { Idle, Brewing, NeedMilk, Steaming, Ready }
    Step step;
    float timer;
    Menu.Line[] order;
    int line;
    Transform customer;
    readonly List<GameObject> made = new List<GameObject>();
    Coroutine move, rippleRun;
    Collider glowFor;
    Vector3 glowAt;
    float glowSize;
    Renderer rippleRenderer;
    MaterialPropertyBlock rippleBlock;
    AudioSource src;

    Menu.Recipe Current => Menu.Recipes[order[line].recipe];

    void Awake()
    {
        src = GetComponent<AudioSource>();
        rippleRenderer = ripple != null ? ripple.GetComponent<Renderer>() : null;
        rippleBlock = new MaterialPropertyBlock();
    }

    // Machine noise for the brew/steam timer: looped so a short clip covers it, stopped when the timer ends.
    void Loop(AudioClip c)
    {
        src.clip = c;
        src.loop = true;
        src.Play();
    }

    public void Take(Menu.Line[] o, Transform who)
    {
        Clear();
        order = o;
        line = 0;
        customer = who;
        Status = $"{Current.name}: tap the espresso machine";
        Go(tillAnchor, false);
    }

    public void Clear()
    {
        foreach (var c in made)
        {
            Destroy(c);
        }
        made.Clear();
        order = null;
        customer = null;
        Served = false;
        step = Step.Idle;
        Status = Waiting;
        src.Stop();
        Go(idleAnchor, false);
    }

    void Update()
    {
        UpdateHint();
        if (order == null || Served)
        {
            return;
        }
        if (step == Step.Brewing || step == Step.Steaming)
        {
            if ((timer -= Time.deltaTime) > 0)
            {
                return;
            }
            src.Stop();
            if (step == Step.Brewing && Current.milk)
            {
                step = Step.NeedMilk;
                Status = $"{Current.name}: tap the milk pitcher";
                return;
            }
            step = Step.Ready;
            var cupTemplate = cups[order[line].recipe];
            int n = order[line].qty;
            for (int i = 0; i < n; i++)
            {
                var c = Instantiate(cupTemplate, cupTemplate.transform.parent);
                c.transform.position += Vector3.forward * ((i - (n - 1) / 2f) * cupGap);   // the ledge runs along Z here
                c.SetActive(true);
                made.Add(c);
            }
            Status = $"{n}x {Current.name}: tap a cup to serve";
            Go(tillAnchor, false);
            return;
        }
        if (!Tapped(out var hit))
        {
            return;
        }
        if (step == Step.Idle && hit.collider == machine)
        {
            step = Step.Brewing;
            timer = brewSeconds;
            Status = $"{Current.name}: brewing...";
            Loop(brewClip);
            Go(brewAnchor, true);
            StartRipple(hit);
        }
        else if (step == Step.NeedMilk && hit.collider == pitcher)
        {
            step = Step.Steaming;
            timer = steamSeconds;
            Status = $"{Current.name}: steaming milk...";
            Loop(steamClip);
            Go(milkAnchor, true);
            StartRipple(hit);
        }
        else if (step == Step.Ready && made.Contains(hit.collider.gameObject))
        {
            StartRipple(hit);
            foreach (var c in made)
            {
                Destroy(c);
            }
            made.Clear();
            step = Step.Idle;
            if (++line == order.Length)
            {
                Served = true;
                Status = "Served!";
                src.PlayOneShot(bellClip);
            }
            else
            {
                Status = $"{Current.name}: tap the espresso machine";
            }
        }
    }

    // "?" over the next tap target: machine when idle, pitcher when milk is due, the middle cup when ready.
    void UpdateHint()
    {
        Collider target = order == null || Served ? null
            : step == Step.Idle ? machine
            : step == Step.NeedMilk ? pitcher
            : step == Step.Ready && made.Count > 0 ? made[made.Count / 2].GetComponent<Collider>()
            : null;
        hint.gameObject.SetActive(target != null);
        if (glow != null)
        {
            glow.gameObject.SetActive(target != null);
        }
        if (target == null)
        {
            glowFor = null;
            return;
        }
        float wave = Mathf.Sin(Time.time * 5f);
        hint.transform.localScale = Vector3.one * (1f + 0.12f * wave);
        hint.alpha = 0.75f + 0.25f * wave;
        var b = target.bounds;
        hint.transform.position = b.center + Vector3.up * (b.extents.y + 0.1f + Mathf.Sin(Time.time * 4) * 0.03f);
        if (glow == null)
        {
            return;
        }
        if (target != glowFor)
        {
            glowFor = target;
            var rs = target.GetComponentsInChildren<Renderer>();
            if (rs.Length > 0)
            {
                var rb = rs[0].bounds;
                for (int i = 1; i < rs.Length; i++)
                {
                    rb.Encapsulate(rs[i].bounds);
                }
                glowAt = new Vector3(rb.center.x, rb.min.y + 0.003f, rb.center.z);
                glowSize = Mathf.Max(rb.size.x, rb.size.z) * 1.3f;
            }
        }
        glow.position = glowAt;
        glow.localScale = Vector3.one * (glowSize * (1f + 0.06f * Mathf.Sin(Time.time * 5f)));
    }

    void StartRipple(RaycastHit h)
    {
        if (ripple == null)
        {
            return;
        }
        if (rippleRun != null)
        {
            StopCoroutine(rippleRun);
        }
        rippleRun = StartCoroutine(Ripple(h));
    }

    // Short unscaled ring pulse at the accepted tap point.
    IEnumerator Ripple(RaycastHit h)
    {
        ripple.SetPositionAndRotation(h.point + h.normal * 0.005f, Quaternion.LookRotation(h.normal));
        ripple.gameObject.SetActive(true);
        const float seconds = 0.25f;
        for (float elapsed = 0; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
        {
            float k = elapsed / seconds;
            float scale = Mathf.Lerp(0.05f, 0.3f, k);
            ripple.localScale = new Vector3(scale, scale, scale);
            if (rippleRenderer != null)
            {
                rippleRenderer.GetPropertyBlock(rippleBlock);
                rippleBlock.SetColor("_BaseColor", new Color(UiTheme.Brass.r, UiTheme.Brass.g, UiTheme.Brass.b, 1f - k));
                rippleRenderer.SetPropertyBlock(rippleBlock);
            }
            yield return null;
        }
        ripple.gameObject.SetActive(false);
        rippleRun = null;
    }

    void Go(Transform anchor, bool reach)
    {
        if (move != null)
        {
            StopCoroutine(move);
        }
        move = StartCoroutine(GoTo(anchor, reach));
    }

    // Walk to the anchor, face its yaw (or the customer at the till), then reach for the tool.
    IEnumerator GoTo(Transform anchor, bool reach)
    {
        yield return barista.WalkTo(anchor.position);
        var to = customer != null ? customer.position - barista.transform.position : Vector3.zero;
        to.y = 0;
        float yaw = anchor == tillAnchor && to.sqrMagnitude > 0.01f ? Quaternion.LookRotation(to).eulerAngles.y : anchor.eulerAngles.y;
        yield return barista.Face(yaw);
        if (reach)
        {
            yield return barista.Reach(1.2f);
        }
    }

    // A press this frame (mouse or touch) that is not over UI, raycast from the main camera.
    static bool Tapped(out RaycastHit hit)
    {
        hit = default;
        var p = Pointer.current;
        var cam = Camera.main;
        if (p == null || !p.press.wasPressedThisFrame || cam == null)
        {
            return false;
        }
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return false;
        }
        return Physics.Raycast(cam.ScreenPointToRay(p.position.ReadValue()), out hit, 100f);
    }
}

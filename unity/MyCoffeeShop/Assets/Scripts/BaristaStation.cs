using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Tap-to-make station for the order at the till: tap the espresso machine (brew timer), tap the milk pitcher when the
// recipe has milk (steam timer), then tap the cup that appears on the ledge serve spot. CustomerSpawner calls Take()
// when a customer reaches the order point, polls Served, and calls Clear() when the customer leaves.
// ponytail: timers only, no fill animation or barista walk; add when Phase 3 animates the barista.
public class BaristaStation : MonoBehaviour
{
    public Collider machine, pitcher;
    public GameObject[] cups;               // inactive templates on the serve spot, indexed like Menu.Recipes
    public float brewSeconds = 3, steamSeconds = 2;

    public int Order { get; private set; } = -1;
    public bool Served { get; private set; }
    public string Status { get; private set; } = Waiting;

    const string Waiting = "Waiting for customers";
    enum Step { Idle, Brewing, NeedMilk, Steaming, Ready }
    Step step;
    float timer;
    GameObject cup;

    public void Take(int recipe)
    {
        Clear();
        Order = recipe;
        Status = $"{Menu.Recipes[recipe].name}: tap the espresso machine";
    }

    public void Clear()
    {
        if (cup != null)
        {
            Destroy(cup);
        }
        cup = null;
        Order = -1;
        Served = false;
        step = Step.Idle;
        Status = Waiting;
    }

    void Update()
    {
        if (Order < 0 || Served)
        {
            return;
        }
        if (step == Step.Brewing || step == Step.Steaming)
        {
            if ((timer -= Time.deltaTime) > 0)
            {
                return;
            }
            if (step == Step.Brewing && Menu.Recipes[Order].milk)
            {
                step = Step.NeedMilk;
                Status = "Tap the milk pitcher";
                return;
            }
            step = Step.Ready;
            cup = Instantiate(cups[Order], cups[Order].transform.parent);
            cup.SetActive(true);
            Status = "Tap the cup to serve";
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
            Status = "Brewing...";
        }
        else if (step == Step.NeedMilk && hit.collider == pitcher)
        {
            step = Step.Steaming;
            timer = steamSeconds;
            Status = "Steaming milk...";
        }
        else if (step == Step.Ready && hit.collider.gameObject == cup)
        {
            Served = true;
            Destroy(cup);
            cup = null;
            Status = "Served!";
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

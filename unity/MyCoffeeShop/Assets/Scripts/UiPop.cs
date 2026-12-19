using UnityEngine;
using UnityEngine.EventSystems;

// Restrained UI motion: pop/slide in on enable or Play(), press shrink on pointer. Uses unscaled time so debug
// 1-5x game speed never alters UI motion. One Update, no allocations.
public class UiPop : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float from = 0.96f, seconds = UiTheme.Panel, rise;
    public bool press = true;
    CanvasGroup group;
    RectTransform rect;
    Vector2 rest;
    float elapsed;
    float pressT;
    bool intro;
    bool down;

    void Awake()
    {
        Cache();
    }

    void OnEnable()
    {
        Play();
    }

    void OnDisable()
    {
        down = false;
        pressT = 0f;
    }

    void Cache()
    {
        if (group == null)
        {
            group = GetComponent<CanvasGroup>();
        }
        if (rect == null)
        {
            rect = transform as RectTransform;
            if (rect != null)
            {
                rest = rect.anchoredPosition;
            }
        }
    }

    // Pop/slide in from `from`/`rise`; call again after content changes for a small nudge.
    public void Play()
    {
        Cache();
        elapsed = 0f;
        pressT = 0f;
        down = false;
        intro = true;
        Apply();
    }

    void Update()
    {
        float delta = Time.unscaledDeltaTime;
        bool changed = false;
        if (intro)
        {
            elapsed += delta;
            if (elapsed >= seconds)
            {
                elapsed = Mathf.Max(seconds, 0.0001f);
                intro = false;
            }
            changed = true;
        }
        float target = down ? 1f : 0f;
        if (!Mathf.Approximately(pressT, target))
        {
            pressT = Mathf.MoveTowards(pressT, target, delta / UiTheme.Press);
            changed = true;
        }
        if (changed)
        {
            Apply();
        }
    }

    void Apply()
    {
        float k = UiTheme.Ease(elapsed / Mathf.Max(seconds, 0.0001f));
        float pressed = press ? Mathf.Lerp(1f, 0.95f, UiTheme.Ease(pressT)) : 1f;
        transform.localScale = Vector3.one * (Mathf.Lerp(from, 1f, k) * pressed);
        if (group != null)
        {
            group.alpha = k;
        }
        if (rect != null && rise != 0f)
        {
            rect.anchoredPosition = new Vector2(rest.x, rest.y + Mathf.Lerp(rise, 0f, k));
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        down = press;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        down = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        down = false;
    }
}

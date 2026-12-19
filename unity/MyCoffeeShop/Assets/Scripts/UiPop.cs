using UnityEngine;
using UnityEngine.EventSystems;

// Restrained UI motion only (press shrink, pop-in on enable, nudge on content change). Uses unscaled time so
// debug 1-5x game speed never alters UI motion.
public class UiPop : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float from = 0.96f, seconds = 0.15f;
    public bool press = true;
    CanvasGroup group;
    bool down;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        Play();
    }

    void OnDisable()
    {
        down = false;
    }

    // Pop in from `from`; call again after content changes for a small nudge.
    public void Play()
    {
        down = false;
        transform.localScale = Vector3.one * from;
        if (group == null)
        {
            group = GetComponent<CanvasGroup>();
        }
        if (group != null)
        {
            group.alpha = 0;
        }
    }

    void Update()
    {
        float delta = Time.unscaledDeltaTime;
        float duration = Mathf.Max(seconds, 0.0001f);
        float target = down ? from : 1f;
        float scaleSpeed = Mathf.Abs(1f - from) / duration;
        transform.localScale = Vector3.one * Mathf.MoveTowards(transform.localScale.x, target, scaleSpeed * delta);
        if (group != null)
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, delta / duration);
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

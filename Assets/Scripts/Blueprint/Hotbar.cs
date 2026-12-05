using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class Hotbar : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private RectTransform panel;
    [SerializeField] private HotbarSlot[] slots;

    [Header("Slide Positions (Anchored Y)")]
    [SerializeField] private float hiddenY = -120f;
    [SerializeField] private float shownY = 0f;
    [SerializeField] private float slideDuration = 0.25f;

    private Tween slideTween;

    void Awake()
    {
        if (panel == null) panel = GetComponent<RectTransform>();
        SetY(hiddenY);
    }

    void OnEnable()
    {
        LevelHotbarSetup.OnHotbarLoaded += Load;

        if (LevelHotbarSetup.LastLoaded.HasValue)
        {
            var data = LevelHotbarSetup.LastLoaded.Value;
            Load(data.items, data.counts);
        }
    }

    void OnDisable()
    {
        LevelHotbarSetup.OnHotbarLoaded -= Load;
        slideTween?.Kill();
    }

    public void OnPointerEnter(PointerEventData eventData) => Show();

    public void OnPointerExit(PointerEventData eventData) => Hide();

    public void Show() => SlideToY(shownY);

    public void Hide() => SlideToY(hiddenY);

    private void SlideToY(float targetY)
    {
        if (panel == null) return;

        slideTween?.Kill();
        slideTween = panel
            .DOAnchorPosY(targetY, slideDuration)
            .SetEase(Ease.OutCubic)
            .SetUpdate(false)
            .SetLink(gameObject);
    }

    private void SetY(float y)
    {
        if (panel == null) return;
        panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, y);
    }

    public void Load(NodeItem[] items, int[] counts)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            bool hasEntry = items != null && counts != null && i < items.Length && i < counts.Length;
            slots[i].Set(hasEntry ? items[i] : null, hasEntry ? counts[i] : 0);
        }
    }
}
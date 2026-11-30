using UnityEngine;
using UnityEngine.EventSystems;

public class Hotbar : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] RectTransform panel;
    [SerializeField] float shownY = 80f;
    [SerializeField] float hiddenY = -20f;
    [SerializeField] HotbarSlot[] slots;

    void Awake() => SetY(hiddenY);

    public void OnPointerEnter(PointerEventData e) => SetY(shownY);

    public void OnPointerExit(PointerEventData e)
    {
        // Tetap terbuka selama pemain sedang menyeret node
        if (!AnyDragging()) SetY(hiddenY);
    }

    void SetY(float y) => panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, y);

    bool AnyDragging()
    {
        foreach (var s in slots)
            if (s.IsDragging) return true;
        return false;
    }

    // Dipanggil dari LevelManager saat level dimuat
    public void Load(NodeItem[] items, int[] counts)
    {
        for (int i = 0; i < slots.Length; i++)
            slots[i].Set(i < items.Length ? items[i] : null, i < counts.Length ? counts[i] : 0);
    }
}
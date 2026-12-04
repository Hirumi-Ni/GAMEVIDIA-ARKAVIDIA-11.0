using UnityEngine;

public class Hotbar : MonoBehaviour
{
    [SerializeField] RectTransform panel;
    [SerializeField] float shownY = 80f;
    [SerializeField] float hiddenY = -120f;
    [SerializeField] HotbarSlot[] slots;

    void Awake() => SetY(hiddenY);

    void OnEnable()
    {
        GameManager.StateChanged += OnStateChanged;
        LevelHotbarSetup.OnHotbarLoaded += Load;

        if (LevelHotbarSetup.LastLoaded.HasValue)
        {
            var data = LevelHotbarSetup.LastLoaded.Value;
            Load(data.items, data.counts);
        }
    }

    void OnDisable()
    {
        GameManager.StateChanged -= OnStateChanged;
        LevelHotbarSetup.OnHotbarLoaded -= Load;
    }

    void OnStateChanged(GameState state)
    {
        SetY(state == GameState.Blueprint ? shownY : hiddenY);
    }

    void SetY(float y) => panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, y);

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
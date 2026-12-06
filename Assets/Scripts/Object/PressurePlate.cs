using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private SourceNode sourceNode;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    private int occupants;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        RefreshSprite();
    }

    private void OnEnable() => RefreshSprite();

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (!IsOccupant(c)) return;
        Debug.Log($"Plate Occupied by {c}");
        occupants++;
        bool active = occupants > 0;
        if (sourceNode != null) sourceNode.SetSignal(active);
        RefreshSprite();
    }

    private void OnTriggerExit2D(Collider2D c)
    {
        if (!IsOccupant(c)) return;
        Debug.Log($"{c} left the Plate");
        occupants = Mathf.Max(0, occupants - 1);
        bool active = occupants > 0;
        if (sourceNode != null) sourceNode.SetSignal(active);
        RefreshSprite();
    }

    private void RefreshSprite()
    {
        if (spriteRenderer == null) return;
        bool isActive = occupants > 0 || (sourceNode != null && sourceNode.Signal);
        spriteRenderer.sprite = isActive ? activeSprite : inactiveSprite;
        AudioManager.Instance.PlayAudio(isActive ? AudioManager.Instance.PRESSURE_PLATE_DOWN : AudioManager.Instance.PRESSURE_PLATE_UP);
    }

    private bool IsOccupant(Collider2D c) => c.CompareTag("Player") || c.CompareTag("Box");
}
using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private SourceNode ui;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        RefreshSprite();
    }

    private void OnEnable() => RefreshSprite();

    public void Interact()
    {
        if (ui == null) return;
        ui.SetSignal(!ui.Signal);
        RefreshSprite();
    }

    private void RefreshSprite()
    {
        if (spriteRenderer == null) return;
        bool isActive = ui != null && ui.Signal;
        spriteRenderer.sprite = isActive ? activeSprite : inactiveSprite;
    }
}
using DG.Tweening;
using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private SourceNode ui;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    [Header("Punch Tween")]
    [SerializeField] private Vector3 punchScale = new Vector3(0.2f, -0.2f, 0f);
    [SerializeField] private float punchDuration = 0.16f;

    private Vector3 baseVisualScale;
    private Tween punchTween;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) baseVisualScale = spriteRenderer.transform.localScale;
        RefreshSprite();
    }

    private void OnEnable() => RefreshSprite();

    private void OnDisable() => punchTween?.Kill();

    public void Interact()
    {
        if (ui == null) return;
        ui.SetSignal(!ui.Signal);
        RefreshSprite();
        PlayVisualPunch();
    }

    private void PlayVisualPunch()
    {
        if (spriteRenderer == null) return;

        Transform visual = spriteRenderer.transform;
        punchTween?.Kill();
        visual.localScale = baseVisualScale;

        punchTween = visual
            .DOPunchScale(punchScale, punchDuration, vibrato: 6, elasticity: 0.6f)
            .SetLink(visual.gameObject)
            .OnComplete(() =>
            {
                if (visual != null) visual.localScale = baseVisualScale;
            });
    }

    private void RefreshSprite()
    {
        if (spriteRenderer == null) return;
        bool isActive = ui != null && ui.Signal;
        spriteRenderer.sprite = isActive ? activeSprite : inactiveSprite;
        AudioManager.Instance.PlayAudio(isActive ? AudioManager.Instance.SWITCH_DOWN : AudioManager.Instance.SWITCH_UP);
    }
}
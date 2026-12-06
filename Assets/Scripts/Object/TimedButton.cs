using DG.Tweening;
using TMPro;
using UnityEngine;

public class MoveTimedButtonWorld : MonoBehaviour, IInteractable
{
    [Header("Circuit Reference")]
    [SerializeField] private MoveTimedButtonSource sourceNode;

    [Header("World UI & Visual")]
    [SerializeField] private TMP_Text movesText;
    [SerializeField] private SpriteRenderer buttonSpriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    [Header("Punch Tween")]
    [SerializeField] private Vector3 punchScale = new Vector3(0.2f, -0.2f, 0f);
    [SerializeField] private float punchDuration = 0.16f;

    private Vector3 baseSpriteScale;
    private Tween punchTween;

    private void Awake()
    {
        if (buttonSpriteRenderer == null) buttonSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (buttonSpriteRenderer != null) baseSpriteScale = buttonSpriteRenderer.transform.localScale;
    }

    private void OnEnable()
    {
        if (sourceNode != null)
        {
            sourceNode.OnButtonUpdated += HandleButtonUpdated;
            HandleButtonUpdated(sourceNode);
        }
        else
        {
            RefreshText(0);
        }
    }

    private void OnDisable()
    {
        if (sourceNode != null) sourceNode.OnButtonUpdated -= HandleButtonUpdated;
        punchTween?.Kill();
    }

    public void Interact()
    {
        Press();
        PlayVisualPunch();
    }

    private void Press()
    {
        if (sourceNode != null) sourceNode.PressButton();
        AudioManager.Instance.PlayAudio(AudioManager.Instance.TIMED_BUTTON_PRESSED);
    }

    private void PlayVisualPunch()
    {
        if (buttonSpriteRenderer == null) return;

        Transform visual = buttonSpriteRenderer.transform;
        punchTween?.Kill();
        visual.localScale = baseSpriteScale;

        punchTween = visual
            .DOPunchScale(punchScale, punchDuration, vibrato: 6, elasticity: 0.6f)
            .SetLink(visual.gameObject)
            .OnComplete(() =>
            {
                if (visual != null) visual.localScale = baseSpriteScale;
            });
    }

    private void HandleButtonUpdated(MoveTimedButtonSource source)
    {
        if (source == null) return;

        RefreshText(source.RemainingMoves);

        if (buttonSpriteRenderer != null)
        {
            if (source.Signal && activeSprite != null) buttonSpriteRenderer.sprite = activeSprite;
            else if (!source.Signal && inactiveSprite != null) buttonSpriteRenderer.sprite = inactiveSprite;
        }
    }

    private void RefreshText(int moves)
    {
        if (movesText == null) return;
        movesText.text = moves > 0 ? $"{moves}" : "0";
        if (moves == 0) AudioManager.Instance.PlayAudio(AudioManager.Instance.TIMED_BUTTON_FINISHED);
    }
}
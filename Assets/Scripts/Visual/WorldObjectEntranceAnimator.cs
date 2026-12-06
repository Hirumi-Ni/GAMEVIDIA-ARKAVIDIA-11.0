using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class WorldObjectEntranceAnimator : MonoBehaviour
{
    private static int nextStaggerIndex;
    private static float lastResetTime = -1f;

    [Header("Target Visuals")]
    [SerializeField] private Transform visualTransform;
    [SerializeField] private SpriteRenderer[] spriteRenderers;
    [SerializeField] private TMP_Text[] tmpTexts;

    [Header("Timing & Motion (Top to Bottom)")]
    [SerializeField] private float startDelay = 0.25f;
    [SerializeField] private float staggerDelay = 0.04f;
    [SerializeField] private float dropDistance = 0.65f;
    [SerializeField] private float animDuration = 0.28f;
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [SerializeField] private Ease fadeEase = Ease.OutQuad;
    [SerializeField] private bool playOnStart = true;

    private Vector3 targetLocalPos;
    private readonly List<Color> baseSpriteColors = new List<Color>();
    private readonly List<Color> baseTextColors = new List<Color>();
    private Sequence entranceSequence;

    private void Awake()
    {
        if (visualTransform == null)
        {
            var sr = GetComponentInChildren<SpriteRenderer>();
            visualTransform = sr != null ? sr.transform : transform;
        }

        if (spriteRenderers == null || spriteRenderers.Length == 0)
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        if (tmpTexts == null || tmpTexts.Length == 0)
            tmpTexts = GetComponentsInChildren<TMP_Text>(true);

        targetLocalPos = visualTransform.localPosition;

        baseSpriteColors.Clear();
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            baseSpriteColors.Add(spriteRenderers[i] != null ? spriteRenderers[i].color : Color.white);
        }

        baseTextColors.Clear();
        for (int i = 0; i < tmpTexts.Length; i++)
        {
            baseTextColors.Add(tmpTexts[i] != null ? tmpTexts[i].color : Color.white);
        }
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayEntrance();
        }
    }

    private void OnDestroy()
    {
        entranceSequence?.Kill();
    }

    private int GetStaggerSlot()
    {
        if (!Mathf.Approximately(lastResetTime, Time.timeSinceLevelLoad))
        {
            lastResetTime = Time.timeSinceLevelLoad;
            nextStaggerIndex = 0;
        }

        int slot = nextStaggerIndex;
        nextStaggerIndex++;
        return slot;
    }

    public void PlayEntrance()
    {
        entranceSequence?.Kill();

        Vector3 startLocalPos = targetLocalPos + new Vector3(0f, dropDistance, 0f);
        visualTransform.localPosition = startLocalPos;
        SetAlpha(0f);

        int slot = GetStaggerSlot();
        float totalDelay = Mathf.Max(0f, startDelay) + slot * Mathf.Max(0f, staggerDelay);
        float progress = 0f;

        entranceSequence = DOTween.Sequence().SetLink(gameObject);
        if (totalDelay > 0f)
            entranceSequence.AppendInterval(totalDelay);

        entranceSequence.Append(
            DOTween.To(() => progress, val =>
            {
                progress = val;
                float easedMove = DOVirtual.EasedValue(0f, 1f, progress, moveEase);
                float easedFade = DOVirtual.EasedValue(0f, 1f, progress, fadeEase);

                if (visualTransform != null)
                    visualTransform.localPosition = Vector3.LerpUnclamped(startLocalPos, targetLocalPos, easedMove);

                SetAlpha(Mathf.Clamp01(easedFade));
            }, 1f, animDuration)
        );

        entranceSequence.OnComplete(() =>
        {
            if (visualTransform != null)
                visualTransform.localPosition = targetLocalPos;

            RestoreBaseColors();
        });
    }

    private void SetAlpha(float alpha)
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null) continue;
            Color c = baseSpriteColors[i];
            c.a = c.a * alpha;
            spriteRenderers[i].color = c;
        }

        for (int i = 0; i < tmpTexts.Length; i++)
        {
            if (tmpTexts[i] == null) continue;
            Color c = baseTextColors[i];
            c.a = c.a * alpha;
            tmpTexts[i].color = c;
        }
    }

    private void RestoreBaseColors()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
                spriteRenderers[i].color = baseSpriteColors[i];
        }

        for (int i = 0; i < tmpTexts.Length; i++)
        {
            if (tmpTexts[i] != null)
                tmpTexts[i].color = baseTextColors[i];
        }
    }
}
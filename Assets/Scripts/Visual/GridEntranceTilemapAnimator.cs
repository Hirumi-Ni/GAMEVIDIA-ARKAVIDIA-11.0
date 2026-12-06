using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridEntranceTilemapAnimator : MonoBehaviour
{
    public enum OrderMode
    {
        TopToBottom,
        DiagonalFromTopLeft,
        BottomToTopLeftToRight
    }

    public static event Action<float> OnEntranceStarted;
    public static event Action OnEntranceFinished;
    public static bool AnyEntrancePlaying { get; private set; }

    [Header("Tilemap Target")]
    [SerializeField] private Tilemap targetTilemap;

    [Header("Motion & Fade (Top to Bottom)")]
    [SerializeField] private float dropDistance = 0.65f;
    [SerializeField] private float tileAnimDuration = 0.28f;
    [SerializeField] private float staggerDelay = 0.025f;
    [SerializeField] private Ease moveEase = Ease.OutCubic;
    [SerializeField] private Ease fadeEase = Ease.OutQuad;
    [SerializeField] private OrderMode orderMode = OrderMode.TopToBottom;
    [SerializeField] private bool playOnStart = true;

    private readonly List<Vector3Int> cellPositions = new List<Vector3Int>();
    private readonly List<Sequence> activeSequences = new List<Sequence>();
    private Tween finishTimerTween;

    public bool IsPlaying { get; private set; }

    public float TotalDuration
    {
        get
        {
            int count = Mathf.Max(0, cellPositions.Count - 1);
            return count * staggerDelay + tileAnimDuration;
        }
    }

    private void Awake()
    {
        if (targetTilemap == null) targetTilemap = GetComponent<Tilemap>();
        CollectOccupiedCells();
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
        ClearSequences();
        finishTimerTween?.Kill();
        if (IsPlaying)
        {
            IsPlaying = false;
            AnyEntrancePlaying = false;
        }
    }

    private void CollectOccupiedCells()
    {
        cellPositions.Clear();
        if (targetTilemap == null) return;

        BoundsInt bounds = targetTilemap.cellBounds;
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (targetTilemap.HasTile(pos))
                {
                    cellPositions.Add(pos);
                }
            }
        }

        cellPositions.Sort((a, b) =>
        {
            switch (orderMode)
            {
                case OrderMode.DiagonalFromTopLeft:
                    int da = (a.x - bounds.xMin) + (bounds.yMax - 1 - a.y);
                    int db = (b.x - bounds.xMin) + (bounds.yMax - 1 - b.y);
                    int cmpDiag = da.CompareTo(db);
                    return cmpDiag != 0 ? cmpDiag : b.y.CompareTo(a.y);

                case OrderMode.BottomToTopLeftToRight:
                    int cmpBottom = a.y.CompareTo(b.y);
                    return cmpBottom != 0 ? cmpBottom : a.x.CompareTo(b.x);

                default: // TopToBottom
                    int cmpTop = b.y.CompareTo(a.y);
                    return cmpTop != 0 ? cmpTop : a.x.CompareTo(b.x);
            }
        });
    }

    public void PlayEntrance()
    {
        if (targetTilemap == null) return;
        if (cellPositions.Count == 0) CollectOccupiedCells();

        ClearSequences();
        finishTimerTween?.Kill();

        float totalDuration = TotalDuration;
        IsPlaying = true;
        AnyEntrancePlaying = true;
        OnEntranceStarted?.Invoke(totalDuration);

        if (cellPositions.Count == 0)
        {
            FinishEntrance();
            return;
        }

        // Mulai dari posisi di atas (+dropDistance) dan transparan
        for (int i = 0; i < cellPositions.Count; i++)
        {
            Vector3Int cell = cellPositions[i];
            targetTilemap.SetTileFlags(cell, TileFlags.None);
            targetTilemap.SetTransformMatrix(cell, Matrix4x4.Translate(new Vector3(0f, dropDistance, 0f)));
            targetTilemap.SetColor(cell, new Color(1f, 1f, 1f, 0f));
        }

        // Animasi turun ke posisi asli (y = 0) secara berurutan
        for (int i = 0; i < cellPositions.Count; i++)
        {
            Vector3Int cell = cellPositions[i];
            float delay = i * staggerDelay;

            float progress = 0f;
            Color baseColor = targetTilemap.GetColor(cell);
            baseColor.a = 1f;

            Sequence seq = DOTween.Sequence().SetLink(gameObject);
            seq.AppendInterval(delay);
            seq.Append(
                DOTween.To(() => progress, val =>
                {
                    progress = val;
                    float easedMove = DOVirtual.EasedValue(0f, 1f, progress, moveEase);
                    float easedFade = DOVirtual.EasedValue(0f, 1f, progress, fadeEase);

                    float currentY = Mathf.Lerp(dropDistance, 0f, easedMove);
                    targetTilemap.SetTransformMatrix(cell, Matrix4x4.Translate(new Vector3(0f, currentY, 0f)));

                    Color c = baseColor;
                    c.a = Mathf.Clamp01(easedFade);
                    targetTilemap.SetColor(cell, c);
                }, 1f, tileAnimDuration)
            );
            seq.OnComplete(() =>
            {
                if (targetTilemap != null)
                {
                    targetTilemap.SetTransformMatrix(cell, Matrix4x4.identity);
                    targetTilemap.SetColor(cell, Color.white);
                }
            });

            activeSequences.Add(seq);
        }

        finishTimerTween = DOVirtual.DelayedCall(Mathf.Max(0.01f, totalDuration), FinishEntrance)
            .SetLink(gameObject);
    }

    private void FinishEntrance()
    {
        IsPlaying = false;
        AnyEntrancePlaying = false;
        OnEntranceFinished?.Invoke();
    }

    private void ClearSequences()
    {
        for (int i = 0; i < activeSequences.Count; i++)
        {
            activeSequences[i]?.Kill();
        }
        activeSequences.Clear();
    }
}
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Box : MonoBehaviour
{
    [Header("Movement & Collision")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float pushDuration = 0.16f;
    [SerializeField] private Ease pushEase = Ease.OutQuad;

    [Header("Visual & Squash")]
    [SerializeField] private Transform visualTransform;
    [SerializeField] private float squashAmount = 0.15f;
    [SerializeField] private float squashDuration = 0.16f;

    [Header("Feel Feedbacks (Optional)")]
    [SerializeField] private MMF_Player onPushFeedback;
    [SerializeField] private MMF_Player onBlockedFeedback;

    private Tween moveTween;
    private Tween squashTween;
    private Vector3 baseVisualScale;

    private Vector2 lastSafePosition;
    private bool hasLastSafePosition;

    public bool IsMoving { get; private set; }
    public float PushDuration => pushDuration;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (visualTransform == null) visualTransform = transform;
        baseVisualScale = visualTransform.localScale;

        lastSafePosition = rb != null ? rb.position : (Vector2)transform.position;
        hasLastSafePosition = true;
    }

    private void OnEnable()
    {
        PlayerMovement.OnBridgeClosed += HandleBridgeClosed;
        lastSafePosition = rb != null ? rb.position : (Vector2)transform.position;
        hasLastSafePosition = true;
    }

    private void OnDisable()
    {
        PlayerMovement.OnBridgeClosed -= HandleBridgeClosed;
    }

    private void OnDestroy()
    {
        moveTween?.Kill();
        squashTween?.Kill();
    }

    private void Update()
    {
        if (!IsMoving && rb != null)
        {
            lastSafePosition = rb.position;
            hasLastSafePosition = true;
        }
    }

    public bool CanPush(Vector2Int dir)
    {
        if (IsMoving) return false;
        Vector2 target = rb.position + (Vector2)dir;
        return Physics2D.OverlapPoint(target, obstacleMask) == null;
    }

    public bool TryPush(Vector2Int dir)
    {
        if (!CanPush(dir))
        {
            onBlockedFeedback?.PlayFeedbacks();
            return false;
        }

        Vector2 target = rb.position + (Vector2)dir;
        IsMoving = true;

        AudioManager.Instance.PlayAudio(AudioManager.Instance.BOX_PUSHED);

        moveTween?.Kill();
        moveTween = rb.DOMove(target, pushDuration)
            .SetEase(pushEase)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                lastSafePosition = rb != null ? rb.position : target;
                hasLastSafePosition = true;
                IsMoving = false;
            });

        PlaySquash(dir);
        onPushFeedback?.PlayFeedbacks();
        return true;
    }

    private void HandleBridgeClosed(BridgeEjectRequest req)
    {
        Vector2 currentPos = rb != null ? rb.position : (Vector2)transform.position;
        if (!req.ContainsPosition(currentPos)) return;

        Vector2 safePos = FindSafePositionOutsideBridge(req, currentPos);
        EjectToSafePosition(safePos, req.EjectDuration);
    }

    private Vector2 FindSafePositionOutsideBridge(BridgeEjectRequest req, Vector2 currentPos)
    {
        if (hasLastSafePosition &&
            !req.ContainsPosition(lastSafePosition) &&
            Physics2D.OverlapPoint(lastSafePosition, req.ObstacleMask) == null)
        {
            return lastSafePosition;
        }

        req.GetTwoTileCenters(out Vector2 tileA, out Vector2 tileB);
        Vector2[] candidates =
        {
            tileA + Vector2.left * req.TileSize,
            tileA + Vector2.right * req.TileSize,
            tileA + Vector2.up * req.TileSize,
            tileA + Vector2.down * req.TileSize,
            tileB + Vector2.left * req.TileSize,
            tileB + Vector2.right * req.TileSize,
            tileB + Vector2.up * req.TileSize,
            tileB + Vector2.down * req.TileSize
        };

        for (int i = 0; i < candidates.Length; i++)
        {
            if (!req.ContainsPosition(candidates[i]) &&
                Physics2D.OverlapPoint(candidates[i], req.ObstacleMask) == null)
            {
                return candidates[i];
            }
        }

        return currentPos;
    }

    public void EjectToSafePosition(Vector2 safePos, float duration = 0.14f)
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        moveTween?.Kill();
        IsMoving = true;

        bool isPlaying = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        if (!isPlaying)
        {
            rb.position = safePos;
            transform.position = safePos;
            lastSafePosition = safePos;
            hasLastSafePosition = true;
            IsMoving = false;
            return;
        }

        moveTween = rb.DOMove(safePos, duration)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                lastSafePosition = safePos;
                hasLastSafePosition = true;
                IsMoving = false;
            });
    }

    private void PlaySquash(Vector2Int dir)
    {
        if (visualTransform == null) return;

        squashTween?.Kill();
        visualTransform.localScale = baseVisualScale;

        Vector3 squashed = dir.x != 0
            ? new Vector3(baseVisualScale.x * (1f + squashAmount), baseVisualScale.y * (1f - squashAmount), baseVisualScale.z)
            : new Vector3(baseVisualScale.x * (1f - squashAmount), baseVisualScale.y * (1f + squashAmount), baseVisualScale.z);

        squashTween = visualTransform
            .DOScale(squashed, squashDuration * 0.5f)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                visualTransform
                    .DOScale(baseVisualScale, squashDuration * 0.5f)
                    .SetEase(Ease.OutBack)
                    .SetLink(gameObject);
            });
    }
}
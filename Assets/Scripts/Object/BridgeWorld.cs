using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public readonly struct BridgeEjectRequest
{
    public readonly Vector2 Center;
    public readonly BridgeWorld.BridgeOrientation Orientation;
    public readonly float TileSize;
    public readonly float TileRadius;
    public readonly float EjectDuration;
    public readonly LayerMask ObstacleMask;

    public BridgeEjectRequest(
        Vector2 center,
        BridgeWorld.BridgeOrientation orientation,
        float tileSize,
        float tileRadius,
        float ejectDuration,
        LayerMask obstacleMask)
    {
        Center = center;
        Orientation = orientation;
        TileSize = tileSize;
        TileRadius = tileRadius;
        EjectDuration = ejectDuration;
        ObstacleMask = obstacleMask;
    }

    public void GetTwoTileCenters(out Vector2 tileA, out Vector2 tileB)
    {
        float half = TileSize * 0.5f;
        if (Orientation == BridgeWorld.BridgeOrientation.Horizontal)
        {
            tileA = Center + Vector2.left * half;
            tileB = Center + Vector2.right * half;
        }
        else
        {
            tileA = Center + Vector2.down * half;
            tileB = Center + Vector2.up * half;
        }
    }

    public bool ContainsPosition(Vector2 pos)
    {
        GetTwoTileCenters(out Vector2 tileA, out Vector2 tileB);
        return Vector2.Distance(pos, tileA) <= TileRadius ||
               Vector2.Distance(pos, tileB) <= TileRadius;
    }
}

public class BridgeWorld : MonoBehaviour
{
    public enum BridgeOrientation { Horizontal, Vertical }

    [Header("Circuit & Collision")]
    [SerializeField] private SinkNode sinkNode;
    [SerializeField] private Collider2D[] obstacleColliders; // Aktif saat jembatan tertutup (pastikan Layer ada di Obstacle Mask Player & Box!)
    [SerializeField] private LayerMask obstacleMask;

    [Header("2-Tile Bridge Layout")]
    [SerializeField] private BridgeOrientation orientation = BridgeOrientation.Horizontal;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private float tileOccupancyRadius = 0.45f;
    [SerializeField] private float ejectDuration = 0.14f;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    [Header("Feedbacks (Optional)")]
    [SerializeField] private MMF_Player onCloseFeedback;

    private Vector3 baseSpriteScale;
    private Tween punchTween;
    private bool lastAppliedOpen;
    private bool hasAppliedOnce;

    private bool SignalActive => sinkNode != null && sinkNode.Value;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) baseSpriteScale = spriteRenderer.transform.localScale;
        ApplyBridgeState(SignalActive, allowEject: false, animate: false);
    }

    private void OnEnable()
    {
        if (sinkNode != null) sinkNode.Changed += HandleSignalChanged;
        ApplyBridgeState(SignalActive, allowEject: false, animate: false);
    }

    private void OnDisable()
    {
        if (sinkNode != null) sinkNode.Changed -= HandleSignalChanged;
        punchTween?.Kill();
    }

    private void HandleSignalChanged(bool isActive)
    {
        bool shouldEject = !isActive && (!hasAppliedOnce || lastAppliedOpen);
        bool isPlaying = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        ApplyBridgeState(isActive, allowEject: shouldEject, animate: isPlaying);
    }

    private void ApplyBridgeState(bool isOpen, bool allowEject, bool animate)
    {
        lastAppliedOpen = isOpen;
        hasAppliedOnce = true;

        if (obstacleColliders != null)
        {
            for (int i = 0; i < obstacleColliders.Length; i++)
            {
                if (obstacleColliders[i] != null)
                    obstacleColliders[i].enabled = !isOpen;
            }
        }

        if (spriteRenderer != null) spriteRenderer.sprite = isOpen ? activeSprite : inactiveSprite;

        AudioManager.Instance.PlayAudio(isOpen ? AudioManager.Instance.BRIDGE_ACTIVATED : AudioManager.Instance.BRIDGE_DEACTIVATED);

        if (animate && spriteRenderer != null)
        {
            Transform visual = spriteRenderer.transform;
            punchTween?.Kill();
            visual.localScale = baseSpriteScale;

            punchTween = visual
                .DOPunchScale(new Vector3(0.14f, -0.14f, 0f), 0.16f, vibrato: 6, elasticity: 0.6f)
                .SetLink(visual.gameObject)
                .OnComplete(() =>
                {
                    if (visual != null) visual.localScale = baseSpriteScale;
                });
        }

        if (!isOpen && allowEject)
        {
            var req = new BridgeEjectRequest(
                transform.position,
                orientation,
                tileSize,
                tileOccupancyRadius,
                ejectDuration,
                obstacleMask
            );
            PlayerMovement.NotifyBridgeClosed(req);

            if (animate)
                onCloseFeedback?.PlayFeedbacks();
        }
    }

    private void OnDrawGizmosSelected()
    {
        float half = tileSize * 0.5f;
        Vector2 center = transform.position;
        Vector2 tileA = orientation == BridgeOrientation.Horizontal
            ? center + Vector2.left * half
            : center + Vector2.down * half;
        Vector2 tileB = orientation == BridgeOrientation.Horizontal
            ? center + Vector2.right * half
            : center + Vector2.up * half;

        Gizmos.color = SignalActive ? Color.green : Color.red;
        Gizmos.DrawWireSphere(tileA, tileOccupancyRadius);
        Gizmos.DrawWireSphere(tileB, tileOccupancyRadius);
    }
}
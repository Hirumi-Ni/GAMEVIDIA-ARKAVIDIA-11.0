using UnityEngine;

public class BridgeWorld : MonoBehaviour
{
    [Header("Circuit Reference")]
    [SerializeField] private BridgeSinkNode sinkNode;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;

    [Header("Raycast Collision / Layer")]
    [SerializeField] private Collider2D blockingCollider;
    [SerializeField] private LayerMask obstacleLayerMask;
    [SerializeField] private LayerMask walkableLayerMask;

    private bool isClosed;
    private int obstacleLayerIndex = -1;
    private int walkableLayerIndex = -1;

    public bool IsClosed => isClosed;

    void Awake()
    {
        obstacleLayerIndex = LayerMaskToIndex(obstacleLayerMask);
        walkableLayerIndex = LayerMaskToIndex(walkableLayerMask);

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (blockingCollider == null) blockingCollider = GetComponentInChildren<Collider2D>();

        ApplyState(sinkNode != null && sinkNode.IsClosed);
    }

    void OnEnable()
    {
        if (sinkNode != null)
        {
            sinkNode.OnStateApplied += ApplyState;
            ApplyState(sinkNode.IsClosed);
        }
    }

    void OnDisable()
    {
        if (sinkNode != null) sinkNode.OnStateApplied -= ApplyState;
    }

    public void ApplyState(bool closed)
    {
        isClosed = closed;

        if (spriteRenderer != null)
            spriteRenderer.sprite = isClosed ? closedSprite : openSprite;

        if (blockingCollider != null)
        {
            int targetLayer = isClosed ? walkableLayerIndex : obstacleLayerIndex;
            if (targetLayer >= 0)
                blockingCollider.gameObject.layer = targetLayer;
        }
    }

    private int LayerMaskToIndex(LayerMask mask)
    {
        int value = mask.value;
        if (value == 0) return -1;

        for (int i = 0; i < 32; i++)
        {
            if ((value & (1 << i)) != 0)
                return i;
        }

        return -1;
    }
}
using UnityEngine;

public class ExitChuteWorld : MonoBehaviour
{
    [SerializeField] private SinkNode sinkNode;
    [SerializeField] private GameScene sceneEnum;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLog = false;

    private bool hasInitializedVisual;
    private bool lastOpenState;

    private bool IsOpen
    {
        get
        {
            if (sinkNode == null) return false;
            bool chuteOk = sinkNode is ExitChuteNode chute ? chute.CanOpen : sinkNode.CanOpen;
            return sinkNode.Value && chuteOk;
        }
    }

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        SyncVisual(playAudio: false);
    }

    private void OnEnable()
    {
        if (sinkNode != null) sinkNode.Changed += HandleStateChanged;
        ExitChuteNode.OnAnyChuteStateChanged += HandleAnyChuteStateChanged;
        SyncVisual(playAudio: false);
    }

    private void OnDisable()
    {
        if (sinkNode != null) sinkNode.Changed -= HandleStateChanged;
        ExitChuteNode.OnAnyChuteStateChanged -= HandleAnyChuteStateChanged;
    }

    private void Update()
    {
        // Pengaman bila CanOpen / sinkNode.Value berubah tanpa memicu event
        bool currentOpen = IsOpen;
        if (!hasInitializedVisual || currentOpen != lastOpenState)
        {
            SyncVisual(playAudio: hasInitializedVisual);
        }
    }

    private void HandleStateChanged(bool _)
    {
        SyncVisual(playAudio: hasInitializedVisual);
    }

    private void HandleAnyChuteStateChanged()
    {
        SyncVisual(playAudio: hasInitializedVisual);
    }

    private void SyncVisual(bool playAudio)
    {
        bool open = IsOpen;

        if (hasInitializedVisual && open == lastOpenState)
        {
            if (spriteRenderer != null)
                spriteRenderer.sprite = open ? activeSprite : inactiveSprite;
            return;
        }

        lastOpenState = open;
        hasInitializedVisual = true;

        if (spriteRenderer != null)
            spriteRenderer.sprite = open ? activeSprite : inactiveSprite;

        if (playAudio && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAudio(
                open ? AudioManager.Instance.TRAPDOOR_OPENING : AudioManager.Instance.TRAPDOOR_CLOSING
            );
        }

        if (enableDebugLog)
        {
            Debug.Log($"[ExitChuteWorld:{name}] SyncVisual -> open={open}, playAudio={playAudio}", this);
        }
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.CompareTag("Player")) return;

        if (IsOpen)
        {
            Debug.Log("Level Complete!");
            GameManager.Instance.CompleteLevel(sceneEnum);
        }
        else
        {
            Debug.Log("Chute tertutup");
        }
    }
}
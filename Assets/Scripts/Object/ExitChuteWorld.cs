using UnityEngine;

public class ExitChuteWorld : MonoBehaviour
{
    [SerializeField] private SinkNode sinkNode;
    [SerializeField] private GameScene sceneEnum;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    private bool IsOpen
    {
        get
        {
            if (sinkNode == null || !sinkNode.Value) return false;
            if (sinkNode is ExitChuteNode chute) return chute.CanOpen;
            return true;
        }
    }

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        RefreshSprite();
    }

    private void OnEnable()
    {
        if (sinkNode != null) sinkNode.Changed += HandleStateChanged;
        RefreshSprite();
    }

    private void OnDisable()
    {
        if (sinkNode != null) sinkNode.Changed -= HandleStateChanged;
    }

    private void HandleStateChanged(bool _) => RefreshSprite();

    private void RefreshSprite()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.sprite = IsOpen ? activeSprite : inactiveSprite;
        AudioManager.Instance.PlayAudio(IsOpen ? AudioManager.Instance.TRAPDOOR_OPENING : AudioManager.Instance.TRAPDOOR_CLOSING);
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
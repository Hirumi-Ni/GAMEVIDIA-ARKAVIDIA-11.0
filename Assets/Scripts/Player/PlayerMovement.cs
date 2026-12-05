using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveDelay = 0.2f;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask interactMask;

    [Header("Sprite Flip")]
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private Transform visualTransform;

    [Header("Interact World Space Indicator")]
    [SerializeField] private GameObject interactIndicatorRoot;
    [SerializeField] private Image interactImage;
    [SerializeField] private Vector3 indicatorOffset = new Vector3(0f, 0.85f, 0f);

    private Rigidbody2D rb;
    private Vector2Int wanted;
    private bool locked;
    private bool lastInteractableState;

    public Vector2Int Facing { get; private set; } = Vector2Int.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (playerSpriteRenderer == null && visualTransform != null)
            playerSpriteRenderer = visualTransform.GetComponentInChildren<SpriteRenderer>();

        if (playerSpriteRenderer == null)
            playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (visualTransform == null && playerSpriteRenderer != null)
            visualTransform = playerSpriteRenderer.transform;

        SetInteractIndicatorVisible(false, true);
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !GameManager.Instance.IsPlaying)
        {
            SetInteractIndicatorVisible(false);
            return;
        }

        UpdateInteractIndicator();

        if (kb.eKey.wasPressedThisFrame) TryInteract();

        if (!locked)
        {
            wanted = ReadDirection(kb);
            if (wanted.x != 0) SetFacingFlip(wanted.x);
        }
    }

    private void FixedUpdate()
    {
        if (locked || wanted == Vector2Int.zero) return;
        TryMove(wanted);
        wanted = Vector2Int.zero;
    }

    private Vector2Int ReadDirection(Keyboard kb)
    {
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) return Vector2Int.left;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) return Vector2Int.right;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) return Vector2Int.up;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) return Vector2Int.down;
        return Vector2Int.zero;
    }

    public void SetFacingFlip(int horizontalDir)
    {
        if (horizontalDir == 0) return;

        bool faceLeft = horizontalDir < 0;

        if (playerSpriteRenderer != null)
        {
            playerSpriteRenderer.flipX = faceLeft;
            return;
        }

        if (visualTransform != null)
        {
            float sign = faceLeft ? -1f : 1f;
            Vector3 scale = visualTransform.localScale;
            scale.x = Mathf.Abs(scale.x) * sign;
            visualTransform.localScale = scale;
        }
    }

    private void TryMove(Vector2Int dir)
    {
        Facing = dir;
        if (dir.x != 0) SetFacingFlip(dir.x);

        Vector2 target = rb.position + (Vector2)dir * tileSize;

        var hit = Physics2D.OverlapPoint(target, obstacleMask);
        if (hit != null)
        {
            var box = hit.GetComponentInParent<Box>();
            if (box == null || !box.TryPush(dir)) return;
        }

        rb.MovePosition(target);
        MoveTimedButtonSource.NotifyPlayerMoved();
        locked = true;
        DOVirtual.DelayedCall(moveDelay, () => locked = false).SetLink(gameObject);
    }

    private IInteractable FindInteractable()
    {
        var hit = Physics2D.OverlapPoint(rb.position, interactMask);
        if (hit == null) return null;
        return hit.GetComponentInParent<IInteractable>();
    }

    private void UpdateInteractIndicator()
    {
        bool hasInteractable = FindInteractable() != null;
        SetInteractIndicatorVisible(hasInteractable);

        if (hasInteractable)
        {
            Transform targetTransform = interactIndicatorRoot != null
                ? interactIndicatorRoot.transform
                : (interactImage != null ? interactImage.transform : null);

            if (targetTransform != null)
                targetTransform.position = transform.position + indicatorOffset;
        }
    }

    private void SetInteractIndicatorVisible(bool visible, bool force = false)
    {
        if (!force && lastInteractableState == visible) return;
        lastInteractableState = visible;

        if (interactIndicatorRoot != null)
            interactIndicatorRoot.SetActive(visible);
        else if (interactImage != null)
            interactImage.gameObject.SetActive(visible);
    }

    private void TryInteract()
    {
        var interactable = FindInteractable();
        if (interactable == null) return;
        interactable.Interact();
    }

    private void OnDrawGizmos()
    {
        Vector2 origin = rb != null ? rb.position : (Vector2)transform.position;
        Vector2 targetPos = origin + (Vector2)Facing * tileSize;

        var hit = Physics2D.OverlapPoint(targetPos);

        Gizmos.color = hit != null ? Color.green : Color.red;
        Gizmos.DrawLine(origin, targetPos);
        Gizmos.DrawWireSphere(targetPos, 0.1f);
    }
}
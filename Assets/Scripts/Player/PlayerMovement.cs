using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveDelay = 0.2f;   
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private LayerMask obstacleMask;  
    [SerializeField] private LayerMask interactMask;

    private Rigidbody2D rb;
    private Vector2Int wanted;
    private bool locked;

    public Vector2Int Facing { get; private set; } = Vector2Int.down;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !GameManager.Instance.IsPlaying) return;

        if (kb.eKey.wasPressedThisFrame) TryInteract();
        if (!locked) wanted = ReadDirection(kb);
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

    private void TryMove(Vector2Int dir)
    {
        Facing = dir;
        Vector2 target = rb.position + (Vector2)dir * tileSize;

        var hit = Physics2D.OverlapPoint(target, obstacleMask);
        if (hit != null)
        {
            var box = hit.GetComponentInParent<Box>();
            if (box == null || !box.TryPush(dir)) return;
        }

        rb.MovePosition(target);
        locked = true;
        DOVirtual.DelayedCall(moveDelay, () => locked = false).SetLink(gameObject);
    }

    private void TryInteract()
    {
        var hit = Physics2D.OverlapPoint(rb.position, interactMask);
        if (hit == null) return;
        hit.GetComponentInParent<IInteractable>()?.Interact();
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
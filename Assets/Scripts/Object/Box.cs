using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Box : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] LayerMask obstacleMask;

    public bool TryPush(Vector2Int dir)
    {
        Vector2 target = rb.position + (Vector2)dir;
        if (Physics2D.OverlapPoint(target, obstacleMask) != null) return false;

        rb.MovePosition(target);
        return true;
    }
}
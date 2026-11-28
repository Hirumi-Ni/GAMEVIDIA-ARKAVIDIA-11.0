using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GridMovement : MonoBehaviour
{
    [SerializeField] private float moveDuration = 0.2f;
    [SerializeField] private float tileSize = 1f;

    private Vector2 input;
    private bool isMoving;

    private void Update()
    {
        if (isMoving) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        Vector2 dir = Vector2.zero;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir.y += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir.y -= 1;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir.x -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir.x += 1;

        if (dir != Vector2.zero)
        {
            if (dir.x != 0) dir.y = 0; // axis priority
            StartCoroutine(Move(dir.normalized));
        }
    }

    private IEnumerator Move(Vector2 direction)
    {
        isMoving = true;
        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)(direction * tileSize);
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, elapsed / moveDuration);
            yield return null;
        }

        transform.position = end;
        isMoving = false;
    }
}

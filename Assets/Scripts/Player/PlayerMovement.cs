using System;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public static event Action<BridgeEjectRequest> OnBridgeClosed;

    public static void NotifyBridgeClosed(BridgeEjectRequest req)
    {
        OnBridgeClosed?.Invoke(req);
    }

    [Header("Movement & Collision")]
    [SerializeField] private float moveDuration = 0.16f;
    [SerializeField] private float moveCooldown = 0.04f;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private Ease moveEase = Ease.OutQuad;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask interactMask;

    [Header("Sprite & Squash")]
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    [SerializeField] private Transform visualTransform;
    [SerializeField] private float squashAmount = 0.12f;

    [Header("Animator States")]
    [SerializeField] private Animator animator;
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private string pushRightStateName = "PushRight";
    [SerializeField] private string pushUpStateName = "PushUp";
    [SerializeField] private string pushDownStateName = "PushDown";

    [Header("Feel Feedbacks (Optional)")]
    [SerializeField] private MMF_Player onMoveFeedback;
    [SerializeField] private MMF_Player onPushFeedback;
    [SerializeField] private MMF_Player onInteractFeedback;

    [Header("Interact World Space Indicator")]
    [SerializeField] private GameObject interactIndicatorRoot;
    [SerializeField] private Image interactImage;
    [SerializeField] private Vector3 indicatorOffset = new Vector3(0f, 0.85f, 0f);

    private Rigidbody2D rb;
    private Vector2Int wanted;
    private bool locked;
    private bool lastInteractableState;
    private bool externalInputLocked;
    private float baseAbsScaleX = 1f;
    private float baseScaleY = 1f;
    private float baseScaleZ = 1f;

    private Vector2 lastSafePosition;
    private bool hasLastSafePosition;

    private Tween moveTween;
    private Tween squashTween;
    private Tween pushAnimResetTween;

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

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (visualTransform != null)
        {
            Vector3 s = visualTransform.localScale;
            baseAbsScaleX = Mathf.Max(0.0001f, Mathf.Abs(s.x));
            baseScaleY = s.y;
            baseScaleZ = s.z;
        }

        lastSafePosition = rb != null ? rb.position : (Vector2)transform.position;
        hasLastSafePosition = true;

        SetInteractIndicatorVisible(false, true);
        PlayIdleAnimation();
    }

    private void OnEnable()
    {
        OnBridgeClosed += HandleBridgeClosed;
        lastSafePosition = rb != null ? rb.position : (Vector2)transform.position;
        hasLastSafePosition = true;
    }

    private void OnDisable()
    {
        OnBridgeClosed -= HandleBridgeClosed;
    }

    private void OnDestroy()
    {
        moveTween?.Kill();
        squashTween?.Kill();
        pushAnimResetTween?.Kill();
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !GameManager.Instance.IsPlaying)
        {
            SetInteractIndicatorVisible(false);
            return;
        }

        if (!locked && rb != null)
        {
            lastSafePosition = rb.position;
            hasLastSafePosition = true;
        }

        bool inputBlocked = externalInputLocked || GridEntranceTilemapAnimator.AnyEntrancePlaying;
        if (inputBlocked)
        {
            wanted = Vector2Int.zero;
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
            scale.x = baseAbsScaleX * sign;
            visualTransform.localScale = scale;
        }
    }

    public void SetExternalInputLock(bool lockedState)
    {
        externalInputLocked = lockedState;
        if (externalInputLocked)
        {
            wanted = Vector2Int.zero;
        }
    }

    private void TryMove(Vector2Int dir)
    {
        Facing = dir;
        if (dir.x != 0) SetFacingFlip(dir.x);

        Vector2 target = rb.position + (Vector2)dir * tileSize;
        bool isPushingBox = false;
        float duration = moveDuration;

        var hit = Physics2D.OverlapPoint(target, obstacleMask);
        if (hit != null)
        {
            var box = hit.GetComponentInParent<Box>();
            if (box == null || !box.TryPush(dir)) return;

            isPushingBox = true;
            duration = Mathf.Max(0.05f, box.PushDuration);
        }

        locked = true;
        MoveTimedButtonSource.NotifyPlayerMoved();

        if (isPushingBox)
        {
            PlayPushAnimation(dir, duration);
            onPushFeedback?.PlayFeedbacks();
        }
        else
        {
            PlayIdleAnimation();
            onMoveFeedback?.PlayFeedbacks();
        }

        PlaySquash(dir, duration);

        moveTween?.Kill();
        moveTween = rb.DOMove(target, duration)
            .SetEase(moveEase)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                lastSafePosition = rb != null ? rb.position : target;
                hasLastSafePosition = true;

                if (moveCooldown > 0f)
                {
                    DOVirtual.DelayedCall(moveCooldown, () => locked = false).SetLink(gameObject);
                    AudioManager.Instance.PlayAudio(AudioManager.Instance.STEP);
                }
                else
                {
                    locked = false;
                    AudioManager.Instance.PlayAudio(AudioManager.Instance.STEP);
                }
            });
    }

    private void PlayPushAnimation(Vector2Int dir, float duration)
    {
        if (animator == null) return;

        string stateName = idleStateName;
        if (dir == Vector2Int.right) stateName = pushRightStateName;
        else if (dir == Vector2Int.left) stateName = pushRightStateName;
        else if (dir == Vector2Int.up) stateName = pushUpStateName;
        else if (dir == Vector2Int.down) stateName = pushDownStateName;

        if (!string.IsNullOrEmpty(stateName))
            animator.CrossFade(stateName, 0.05f);

        pushAnimResetTween?.Kill();
        pushAnimResetTween = DOVirtual.DelayedCall(duration, PlayIdleAnimation).SetLink(gameObject);
    }

    private void PlayIdleAnimation()
    {
        if (animator == null || string.IsNullOrEmpty(idleStateName)) return;
        animator.CrossFade(idleStateName, 0.05f);
    }

    private void PlaySquash(Vector2Int dir, float duration)
    {
        if (visualTransform == null) return;

        float currentSign = visualTransform.localScale.x < 0f ? -1f : 1f;
        Vector3 normalScale = new Vector3(baseAbsScaleX * currentSign, baseScaleY, baseScaleZ);

        float sx = dir.x != 0 ? 1f + squashAmount : 1f - squashAmount * 0.75f;
        float sy = dir.x != 0 ? 1f - squashAmount * 0.75f : 1f + squashAmount;
        Vector3 stretchScale = new Vector3(baseAbsScaleX * sx * currentSign, baseScaleY * sy, baseScaleZ);

        squashTween?.Kill();
        visualTransform.localScale = normalScale;

        float half = Mathf.Max(0.02f, duration * 0.5f);
        squashTween = visualTransform
            .DOScale(stretchScale, half)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                float signNow = visualTransform.localScale.x < 0f ? -1f : 1f;
                Vector3 endScale = new Vector3(baseAbsScaleX * signNow, baseScaleY, baseScaleZ);
                visualTransform
                    .DOScale(endScale, half)
                    .SetEase(Ease.OutBack)
                    .SetLink(gameObject);
            });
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
        onInteractFeedback?.PlayFeedbacks();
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
        locked = true;
        wanted = Vector2Int.zero;

        bool isPlaying = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        if (!isPlaying)
        {
            rb.position = safePos;
            transform.position = safePos;
            lastSafePosition = safePos;
            hasLastSafePosition = true;
            locked = false;
            return;
        }

        moveTween = rb.DOMove(safePos, duration)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                lastSafePosition = safePos;
                hasLastSafePosition = true;
                locked = false;
            });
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
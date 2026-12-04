using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] Image iconImage;
    [SerializeField] TMP_Text countText;
    [SerializeField] RectTransform canvasLayer; 
    [SerializeField] CanvasGroup slotCanvasGroup;

    NodeItem item;
    int count;
    CircuitNode dragging;
    RectTransform draggingRect;
    Canvas parentCanvas;

    public bool IsDragging => dragging != null;

    void Awake()
    {
        parentCanvas = GetComponentInParent<Canvas>();
        if (slotCanvasGroup == null)
            slotCanvasGroup = GetComponent<CanvasGroup>();
    }

    public void Set(NodeItem newItem, int newCount)
    {
        item = newItem;
        count = Mathf.Max(0, newCount);
        gameObject.SetActive(item != null);
        RefreshVisual();
    }

    void RefreshVisual()
    {
        bool hasNode = item != null && count > 0;

        if (slotCanvasGroup != null)
        {
            slotCanvasGroup.alpha = hasNode ? 1f : 0f;
            slotCanvasGroup.interactable = hasNode;
            slotCanvasGroup.blocksRaycasts = hasNode;
        }
        else
        {
            if (iconImage != null) iconImage.enabled = hasNode && item.icon != null;
            if (countText != null) countText.enabled = hasNode;
        }

        if (!hasNode) return;

        if (iconImage != null)
        {
            iconImage.sprite = item.icon;
            iconImage.enabled = item.icon != null;
        }

        if (countText != null) countText.text = $"x{count}";
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (item == null || count <= 0 || item.prefab == null) return;

        Transform targetParent = canvasLayer != null ? (Transform)canvasLayer : transform.parent;
        dragging = Instantiate(item.prefab, targetParent, false);
        dragging.gameObject.name = $"{item.name}_Instance";
        dragging.gameObject.SetActive(true);

        draggingRect = dragging.GetComponent<RectTransform>();
        if (draggingRect != null)
        {
            draggingRect.localScale = Vector3.one;
            draggingRect.localRotation = Quaternion.identity;
        }

        MoveToPointer(e);
        count--;
        RefreshVisual();
    }

    public void OnDrag(PointerEventData e)
    {
        if (dragging == null) return;
        MoveToPointer(e);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (dragging == null) return;

        if (IsPointerOverHotbar(e))
        {
            DisconnectNode(dragging);
            Destroy(dragging.gameObject);
            count++;
            RefreshVisual();
        }

        dragging = null;
        draggingRect = null;
        CircuitSolver.Refresh();
    }

    void MoveToPointer(PointerEventData e)
    {
        if (dragging == null) return;

        Camera cam = GetEventCamera();

        if (draggingRect != null && canvasLayer != null)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasLayer, e.position, cam, out Vector2 localPoint))
            {
                draggingRect.anchoredPosition = localPoint;
                return;
            }
        }

        dragging.transform.position = e.position;
    }

    bool IsPointerOverHotbar(PointerEventData e)
    {
        Hotbar hotbar = GetComponentInParent<Hotbar>();
        if (hotbar == null) return false;

        RectTransform hotbarRect = hotbar.GetComponent<RectTransform>();
        if (hotbarRect == null) return false;

        return RectTransformUtility.RectangleContainsScreenPoint(hotbarRect, e.position, GetEventCamera());
    }

    Camera GetEventCamera()
    {
        if (parentCanvas == null || parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;
        return parentCanvas.worldCamera != null ? parentCanvas.worldCamera : Camera.main;
    }

    void DisconnectNode(CircuitNode node)
    {
        if (node.Output != null)
        {
            foreach (var other in CircuitNode.All)
                foreach (var input in other.Inputs)
                    if (input != null && input.Source == node.Output)
                        input.Source = null;
        }

        foreach (var input in node.Inputs)
            if (input != null) input.Source = null;
    }
}
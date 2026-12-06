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
        if (item == null || count <= 0 || item.prefab == null || canvasLayer == null) return;

        Camera cam = GetEventCamera();

        dragging = Instantiate(item.prefab, canvasLayer, false);
        dragging.gameObject.name = $"{item.name}_Instance";
        dragging.gameObject.SetActive(true);

        var rect = dragging.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
        }

        // Taruh node tepat di kursor, lalu hitung offset dari posisi itu (offset ≈ 0)
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasLayer, e.position, cam, out Vector3 world))
            dragging.transform.position = world;

        dragging.BeginMove(e.position, cam);

        count--;
        RefreshVisual();
    }

    public void OnDrag(PointerEventData e)
    {
        if (dragging != null)
            dragging.MoveTo(e.position, GetEventCamera());
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (dragging == null) return;

        // Dilepas di area hotbar: node dikembalikan ke slot
        if (IsPointerOverHotbar(e))
        {
            DisconnectNode(dragging);
            Destroy(dragging.gameObject);
            count++;
            RefreshVisual();
        }

        dragging = null;
        CircuitSolver.Refresh();
    }

    bool IsPointerOverHotbar(PointerEventData e)
    {
        Hotbar hotbar = GetComponentInParent<Hotbar>();
        if (hotbar == null) return false;

        var hotbarRect = hotbar.GetComponent<RectTransform>();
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
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] Image iconImage;
    [SerializeField] Transform canvasLayer;   // tempat node dibuat

    NodeItem item;
    int count;
    CircuitNode dragging;

    public bool IsDragging => dragging != null;

    public void Set(NodeItem newItem, int newCount)
    {
        item = newItem;
        count = newCount;
        iconImage.sprite = item != null ? item.icon : null;
        iconImage.enabled = item != null;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (item == null || count <= 0) return;

        dragging = Instantiate(item.prefab, canvasLayer);
        dragging.transform.position = e.position;
        count--;
    }

    public void OnDrag(PointerEventData e)
    {
        if (dragging != null) dragging.Move(e.delta);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (dragging == null) return;

        // Dilepas di area hotbar: node dikembalikan ke slot
        if (e.pointerEnter != null && e.pointerEnter.GetComponentInParent<Hotbar>() != null)
        {
            Destroy(dragging.gameObject);
            count++;
        }

        dragging = null;
        CircuitSolver.Refresh();
    }
}
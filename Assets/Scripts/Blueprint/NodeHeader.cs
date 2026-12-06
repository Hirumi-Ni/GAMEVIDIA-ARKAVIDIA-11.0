using UnityEngine;
using UnityEngine.EventSystems;

public class NodeHeader : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [SerializeField] private CircuitNode node;

    public void OnBeginDrag(PointerEventData e)
    {
        node.BeginMove(e.position, e.pressEventCamera);
    }

    public void OnDrag(PointerEventData e)
    {
        node.MoveTo(e.position, e.pressEventCamera);
    }
}
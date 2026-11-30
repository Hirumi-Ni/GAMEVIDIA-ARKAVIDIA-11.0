using UnityEngine;
using UnityEngine.EventSystems;

public class DragPoint : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Port from;
    public Port From => from;

    public void OnBeginDrag(PointerEventData e)
    {
        CircuitSolver.DisconnectOutput(from); 
        CableRenderer.BeginPreview(from);
    }
    public void OnDrag(PointerEventData e) => CableRenderer.MovePreview(e.position);
    public void OnEndDrag(PointerEventData e) => CableRenderer.EndPreview();
}
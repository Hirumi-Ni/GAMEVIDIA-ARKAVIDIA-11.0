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
        AudioManager.Instance.PlayAudio(AudioManager.Instance.NODE_DRAGGED);
    }
    public void OnDrag(PointerEventData e) => CableRenderer.MovePreview(e.position);
    public void OnEndDrag(PointerEventData e)
    {
        CableRenderer.EndPreview();
        AudioManager.Instance.PlayAudio(AudioManager.Instance.CABLE_DISCONNECTED);
    }
}
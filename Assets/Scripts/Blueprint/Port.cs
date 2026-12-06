using UnityEngine;
using UnityEngine.EventSystems;

public class Port : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [SerializeField] private bool isInput;

    public bool IsInput => isInput;
    public CircuitNode Owner { get; private set; }
    public Port Source { get; set; }   
    public RectTransform Rect => (RectTransform)transform;

    void Awake() => Owner = GetComponentInParent<CircuitNode>();

    public void OnDrop(PointerEventData e)
    {
        if (!isInput || e.pointerDrag == null) return;
        var drag = e.pointerDrag.GetComponent<DragPoint>();
        if (drag == null || drag.From.IsInput) return;

        Source = drag.From;
        CircuitSolver.Refresh();
        AudioManager.Instance.PlayAudio(AudioManager.Instance.CABLE_CONNECTED);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (!isInput || e.button != PointerEventData.InputButton.Right) return;
        Source = null;
        CircuitSolver.Refresh();
    }
}
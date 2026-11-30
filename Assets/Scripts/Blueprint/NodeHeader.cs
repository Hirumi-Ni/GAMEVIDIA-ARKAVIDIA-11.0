using UnityEngine;
using UnityEngine.EventSystems;

public class NodeHeader : MonoBehaviour, IDragHandler
{
    [SerializeField] private CircuitNode node;
    public void OnDrag(PointerEventData e) => node.Move(e.delta);
}
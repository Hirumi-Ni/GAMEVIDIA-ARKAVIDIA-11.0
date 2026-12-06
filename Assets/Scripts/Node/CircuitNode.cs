using System.Collections.Generic;
using UnityEngine;

public enum NodeType
{
    Plate, Lever, TimedButton, StaticPower,
    Chute, Bridge,
    NOT, AND, XOR
}

public abstract class CircuitNode : MonoBehaviour
{
    public static List<CircuitNode> All = new();

    [SerializeField] private NodeType nodeType;
    [SerializeField] private Port[] inputs;
    [SerializeField] private Port output;

    public NodeType Type => nodeType;
    public Port[] Inputs => inputs;
    public Port Output => output;
    public bool LastOutput { get; set; }
    private Vector3 dragOffset;

    protected virtual void Awake() => All.Add(this);
    protected virtual void OnDestroy() => All.Remove(this);

    public virtual void BeginMove(Vector2 screenPos, Camera cam)
    {
        var parent = (RectTransform)transform.parent;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parent, screenPos, cam, out Vector3 world))
            dragOffset = transform.position - world;

        CableRenderer.RedrawAll();
    }

    public virtual void MoveTo(Vector2 screenPos, Camera cam)
    {
        var parent = (RectTransform)transform.parent;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parent, screenPos, cam, out Vector3 world))
        {
            transform.position = world + dragOffset;
            CableRenderer.RedrawAll();
        }
    }

    public abstract bool Evaluate(bool[] values);

    public virtual bool Evaluate(bool[] values, bool[] hasInput) => Evaluate(values);
}
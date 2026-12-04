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

    protected virtual void Awake() => All.Add(this);
    protected virtual void OnDestroy() => All.Remove(this);

    public virtual void Move(Vector2 delta)
    {
        transform.position += (Vector3)delta;
        CableRenderer.RedrawAll(); 
    }

    public abstract bool Evaluate(bool[] values);

    public virtual bool Evaluate(bool[] values, bool[] hasInput) => Evaluate(values);
}
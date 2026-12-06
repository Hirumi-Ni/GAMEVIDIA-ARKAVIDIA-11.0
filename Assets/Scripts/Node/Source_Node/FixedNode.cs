using UnityEngine;

public abstract class FixedNode : CircuitNode
{
    public override void BeginMove(Vector2 screenPos, Camera cam) { }
    public override void MoveTo(Vector2 screenPos, Camera cam) { }
}
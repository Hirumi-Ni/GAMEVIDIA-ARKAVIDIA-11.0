using System;

public class BridgeSinkNode : SinkNode
{
    public event Action<bool> OnStateApplied;

    public bool IsClosed { get; private set; }

    public override void Apply(bool state)
    {
        base.Apply(state);
        IsClosed = state;
        OnStateApplied?.Invoke(state);
    }
}
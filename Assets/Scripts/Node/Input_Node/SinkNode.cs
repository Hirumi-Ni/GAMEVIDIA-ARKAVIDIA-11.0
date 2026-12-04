using System;

public abstract class SinkNode : FixedNode
{
    public event Action<bool> Changed;
    public bool Value { get; private set; }

    public virtual bool CanOpen => true;

    public override bool Evaluate(bool[] values) => CanOpen && values.Length > 0 && Array.TrueForAll(values, v => v);

    public virtual void Apply(bool value)
    {
        if (Value == value) return;
        Value = value;
        Changed?.Invoke(value);
    }
}
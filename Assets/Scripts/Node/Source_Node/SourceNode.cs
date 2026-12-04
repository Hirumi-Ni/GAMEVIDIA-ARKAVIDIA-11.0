using UnityEngine;
using UnityEngine.UI;

public class SourceNode : FixedNode
{
    [SerializeField] private Image lamp;  
    public bool Signal { get; private set; }

    public void SetSignal(bool value)
    {
        if (Signal == value) return;
        Signal = value;
        if (lamp != null) lamp.color = value ? Color.green : Color.gray;
        CircuitSolver.Refresh();
    }

    public override bool Evaluate(bool[] _) => Signal;
}
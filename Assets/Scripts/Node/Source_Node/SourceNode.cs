using UnityEngine;
using UnityEngine.UI;

public class SourceNode : FixedNode
{
    [SerializeField] private Image lamp;
    [SerializeField] private bool startActive = false;

    public bool Signal { get; private set; }
    public bool StartActive => startActive;

    protected virtual void Start()
    {
        if (startActive)
        {
            SetSignal(true);
        }
        else if (lamp != null)
        {
            lamp.color = Color.gray;
        }
    }

    public void SetSignal(bool value)
    {
        if (Signal == value) return;
        Signal = value;
        if (lamp != null) lamp.color = value ? Color.green : Color.gray;
        CircuitSolver.Refresh();
    }

    public override bool Evaluate(bool[] _) => Signal;
}
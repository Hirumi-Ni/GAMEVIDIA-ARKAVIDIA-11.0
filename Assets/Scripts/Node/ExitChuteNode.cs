using TMPro;
using UnityEngine;

public class ExitChuteNode : SinkNode
{
    [SerializeField] private TMP_Text counter;

    public override bool CanOpen => CircuitSolver.AllSourcesConnected;

    public void UpdateCounter()
    {
        if (counter != null) counter.text = $"{CircuitSolver.ConnectedSources}/{CircuitSolver.TotalSources}";
    }
}
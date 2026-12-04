using TMPro;
using UnityEngine;

public class ExitChuteNode : SinkNode
{
    [SerializeField] private TMP_Text counter;
    [SerializeField] private int requiredInputs = 1;

    public int RequiredInputs => Mathf.Max(1, requiredInputs);

    public int ActiveInputs
    {
        get
        {
            int count = 0;
            foreach (var input in Inputs)
            {
                if (input != null && input.Source != null && input.Source.Owner != null && input.Source.Owner.LastOutput)
                    count++;
            }
            return count;
        }
    }

    public override bool CanOpen =>
        ActiveInputs >= RequiredInputs &&
        CircuitSolver.AllSourcesConnected;

    public override void Apply(bool state)
    {
        bool open = state && CanOpen;
        base.Apply(open);
    }

    public void UpdateCounter()
    {
        if (counter != null) counter.text = $"{ActiveInputs}/{RequiredInputs}";
    }
}
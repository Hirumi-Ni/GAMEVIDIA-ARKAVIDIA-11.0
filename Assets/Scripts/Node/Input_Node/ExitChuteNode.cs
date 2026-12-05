using System;
using System.Collections.Generic;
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
            var visited = new HashSet<object>();
            int count = 0;

            if (Inputs == null) return 0;

            foreach (var input in Inputs)
            {
                if (input == null || input.Source == null || input.Source.Owner == null) continue;
                count += CountActiveUpstream(input.Source.Owner, visited);
            }

            return count;
        }
    }

    private int CountActiveUpstream(object nodeObj, HashSet<object> visited)
    {
        if (nodeObj == null || !visited.Add(nodeObj)) return 0;

        if (nodeObj is SourceNode source)
        {
            bool active = source.Signal || source.LastOutput;
            return active ? 1 : 0;
        }

        var propLastOutput = nodeObj.GetType().GetProperty("LastOutput");
        bool nodeOutput = propLastOutput != null && (bool)propLastOutput.GetValue(nodeObj);
        if (!nodeOutput) return 0;

        var propInputs = nodeObj.GetType().GetProperty("Inputs");
        var upstreamInputs = propInputs?.GetValue(nodeObj) as System.Collections.IEnumerable;
        if (upstreamInputs == null) return 1;

        int sum = 0;
        foreach (var upIn in upstreamInputs)
        {
            if (upIn == null) continue;
            var pSrc = upIn.GetType().GetProperty("Source");
            var src = pSrc?.GetValue(upIn);
            var pOwner = src?.GetType().GetProperty("Owner");
            var owner = pOwner?.GetValue(src);

            sum += CountActiveUpstream(owner, visited);
        }

        return sum > 0 ? sum : 1;
    }

    public override bool CanOpen => ActiveInputs >= RequiredInputs;

    public override bool Evaluate(bool[] values)
    {
        if (!CanOpen || values == null || values.Length == 0) return false;
        return Array.Exists(values, v => v);
    }

    public override void Apply(bool state)
    {
        bool open = state && CanOpen;
        base.Apply(open);
        UpdateCounter();
    }

    public void UpdateCounter()
    {
        if (counter != null) counter.text = $"{ActiveInputs}/{RequiredInputs}";
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ExitChuteNode : SinkNode
{
    public static event Action OnAnyChuteStateChanged;

    [Serializable]
    public struct RequiredNodeRequirement
    {
        public NodeItem nodeItem;
        [Min(1)] public int requiredAmount;
    }

    [Header("Chute Requirement")]
    [SerializeField] private TMP_Text counter;
    [SerializeField] private int requiredInputs = 1;

    [Header("Manual Required Nodes (Optional)")]
    [Tooltip("Kosongkan jika level tidak mewajibkan node tertentu.")]
    [SerializeField] private List<RequiredNodeRequirement> requiredNodes = new List<RequiredNodeRequirement>();
    [SerializeField] private bool requireAllSpecifiedNodesUsed = true;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLog = true;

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

    private void OnEnable()
    {
        UpdateCounter();
        LogChuteStatus("OnEnable");
    }

    [ContextMenu("Debug Chute Status")]
    public void LogChuteStatus(string tag = "Manual")
    {
        if (!enableDebugLog) return;

        bool inputsOk = ActiveInputs >= RequiredInputs;
        bool nodesOk = AreRequiredNodesUsed(logDetails: true);

        Debug.Log(
            $"[ExitChuteNode:{name} | {tag}] Value={Value}, CanOpen={CanOpen} | " +
            $"ActiveInputs={ActiveInputs}/{RequiredInputs} (inputsOk={inputsOk}), " +
            $"nodesOk={nodesOk} (requiredNodesCount={(requiredNodes != null ? requiredNodes.Count : 0)})",
            this
        );
    }

    public bool AreRequiredNodesUsed() => AreRequiredNodesUsed(logDetails: false);

    public bool AreRequiredNodesUsed(bool logDetails)
    {
        if (!requireAllSpecifiedNodesUsed || requiredNodes == null || requiredNodes.Count == 0)
            return true;

        bool hasAnyValidEntry = false;
        HashSet<object> upstreamOfChute = CollectUpstreamOfChute();
        List<object> connectedNodes = CollectConnectedCircuitNodes(upstreamOfChute);

        if (enableDebugLog && logDetails)
        {
            Debug.Log(
                $"[ExitChuteNode:{name}] upstreamOfChute={upstreamOfChute.Count}, connectedNodesWithInput={connectedNodes.Count}",
                this
            );
        }

        for (int i = 0; i < requiredNodes.Count; i++)
        {
            RequiredNodeRequirement req = requiredNodes[i];
            if (req.nodeItem == null) continue;

            hasAnyValidEntry = true;
            int needed = Mathf.Max(1, req.requiredAmount);
            int matchedCount = 0;

            for (int j = 0; j < connectedNodes.Count; j++)
            {
                if (MatchesNodeItem(connectedNodes[j], req.nodeItem))
                    matchedCount++;
            }

            if (enableDebugLog && logDetails)
            {
                Debug.Log(
                    $"[ExitChuteNode:{name}] Req[{i}] '{req.nodeItem.name}': matched={matchedCount}/{needed}",
                    this
                );
            }

            if (matchedCount < needed)
                return false;
        }

        return !hasAnyValidEntry || true;
    }

    private HashSet<object> CollectUpstreamOfChute()
    {
        var visited = new HashSet<object>();
        if (Inputs == null) return visited;

        var queue = new Queue<object>();
        foreach (var input in Inputs)
        {
            if (input?.Source?.Owner != null && visited.Add(input.Source.Owner))
                queue.Enqueue(input.Source.Owner);
        }

        while (queue.Count > 0)
        {
            object current = queue.Dequeue();
            var propInputs = current.GetType().GetProperty("Inputs");
            var upInputs = propInputs?.GetValue(current) as IEnumerable;
            if (upInputs == null) continue;

            foreach (var upIn in upInputs)
            {
                if (upIn == null) continue;
                var src = upIn.GetType().GetProperty("Source")?.GetValue(upIn);
                var owner = src?.GetType().GetProperty("Owner")?.GetValue(src);
                if (owner != null && visited.Add(owner))
                    queue.Enqueue(owner);
            }
        }

        return visited;
    }

    private static List<object> CollectConnectedCircuitNodes(HashSet<object> upstreamOfChute)
    {
        var result = new List<object>();
        foreach (object nodeObj in upstreamOfChute)
        {
            if (nodeObj is Component comp && !comp.gameObject.activeInHierarchy)
                continue;

            if (HasConnectedInput(nodeObj))
                result.Add(nodeObj);
        }
        return result;
    }

    private static bool HasConnectedInput(object nodeObj)
    {
        if (nodeObj == null) return false;
        var propInputs = nodeObj.GetType().GetProperty("Inputs");
        var upInputs = propInputs?.GetValue(nodeObj) as IEnumerable;
        if (upInputs == null) return false;

        foreach (var upIn in upInputs)
        {
            if (upIn == null) continue;
            var src = upIn.GetType().GetProperty("Source")?.GetValue(upIn);
            if (src != null) return true;
        }

        return false;
    }

    private static bool MatchesNodeItem(object nodeObj, NodeItem targetItem)
    {
        if (nodeObj == null || targetItem == null) return false;

        var type = nodeObj.GetType();
        var prop = type.GetProperty("NodeItem") ?? type.GetProperty("Item") ?? type.GetProperty("SourceItem");
        if (prop != null && prop.GetValue(nodeObj) is NodeItem pItem)
            return pItem == targetItem;

        var field = type.GetField("nodeItem") ?? type.GetField("item") ?? type.GetField("sourceItem");
        if (field != null && field.GetValue(nodeObj) is NodeItem fItem)
            return fItem == targetItem;

        if (nodeObj is Component comp)
        {
            string compName = comp.gameObject.name.ToLowerInvariant();
            string itemName = targetItem.name.ToLowerInvariant();
            if (compName.Contains(itemName) || itemName.Contains(compName))
                return true;
        }

        return false;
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
        var upstreamInputs = propInputs?.GetValue(nodeObj) as IEnumerable;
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

    public override bool CanOpen => ActiveInputs >= RequiredInputs && AreRequiredNodesUsed();

    public override bool Evaluate(bool[] values)
    {
        bool result = CanOpen && values != null && values.Length > 0 && Array.Exists(values, v => v);
        if (enableDebugLog)
        {
            Debug.Log(
                $"[ExitChuteNode:{name}] Evaluate -> result={result}, CanOpen={CanOpen}, " +
                $"valuesLen={(values != null ? values.Length : -1)}, anyTrue={(values != null && Array.Exists(values, v => v))}",
                this
            );
        }
        return result;
    }

    public override void Apply(bool state)
    {
        bool open = state && CanOpen;
        if (enableDebugLog)
        {
            Debug.Log(  
                $"[ExitChuteNode:{name}] Apply(state={state}) -> open={open} (CanOpen={CanOpen}, ActiveInputs={ActiveInputs}/{RequiredInputs})",
                this
            );
        }
        base.Apply(open);
        UpdateCounter();
    }

    public void UpdateCounter()
    {
        if (counter != null) counter.text = $"{ActiveInputs}/{RequiredInputs}";
        OnAnyChuteStateChanged?.Invoke();
    }
}
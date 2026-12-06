using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ExitChuteNodeHintUI : MonoBehaviour
{
    [Serializable]
    public struct RequiredNodeRequirement
    {
        public NodeItem nodeItem;
        [Min(1)] public int requiredAmount;
    }

    [Header("References")]
    [SerializeField] private ExitChuteNode exitChuteNode;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private string warningMessage = "Connect all required nodes first!";

    [Header("Manual Required Nodes (Optional)")]
    [Tooltip("Biarkan kosong jika level tidak punya syarat node tertentu.")]
    [SerializeField] private List<RequiredNodeRequirement> requiredNodes = new List<RequiredNodeRequirement>();

    [Header("Juice Settings")]
    [SerializeField] private float punchScale = 0.14f;
    [SerializeField] private float punchDuration = 0.22f;
    [SerializeField] private int punchVibrato = 5;

    private Vector3 baseScale = Vector3.one;
    private Tween juiceTween;
    private bool lastShouldShowHint;

    private void Awake()
    {
        if (hintText != null)
        {
            baseScale = hintText.transform.localScale;
            hintText.text = warningMessage;
            hintText.gameObject.SetActive(false);
        }

        if (exitChuteNode == null)
            exitChuteNode = FindFirstObjectByType<ExitChuteNode>();
    }

    private void OnEnable()
    {
        if (exitChuteNode == null)
            exitChuteNode = FindFirstObjectByType<ExitChuteNode>();

        ExitChuteNode.OnAnyChuteStateChanged += HandleChuteStateChanged;

        lastShouldShowHint = false;
        RefreshHintState(forceJuice: false);
    }

    private void OnDisable()
    {
        ExitChuteNode.OnAnyChuteStateChanged -= HandleChuteStateChanged;

        juiceTween?.Kill();
        if (hintText != null)
        {
            hintText.transform.localScale = baseScale;
            hintText.gameObject.SetActive(false);
        }
    }

    private void HandleChuteStateChanged()
    {
        RefreshHintState(forceJuice: false);
    }

    public void RefreshHintState(bool forceJuice = false)
    {
        if (hintText == null) return;

        if (exitChuteNode == null)
            exitChuteNode = FindFirstObjectByType<ExitChuteNode>();

        bool sourcesReady = exitChuteNode != null && exitChuteNode.ActiveInputs >= exitChuteNode.RequiredInputs;
        bool allNodesUsed = AreAllRequiredNodesUsed();
        bool shouldShow = sourcesReady && !allNodesUsed;

        if (shouldShow)
        {
            hintText.text = warningMessage;
            if (!hintText.gameObject.activeSelf)
                hintText.gameObject.SetActive(true);

            if (!lastShouldShowHint || forceJuice)
                PlayHintJuice();
        }
        else
        {
            if (hintText.gameObject.activeSelf)
                hintText.gameObject.SetActive(false);

            juiceTween?.Kill();
            hintText.transform.localScale = baseScale;
        }

        lastShouldShowHint = shouldShow;
    }

    private void PlayHintJuice()
    {
        if (hintText == null) return;

        Transform t = hintText.transform;
        juiceTween?.Kill();
        t.localScale = baseScale;

        juiceTween = t.DOPunchScale(
                new Vector3(punchScale, punchScale, 0f),
                punchDuration,
                punchVibrato,
                elasticity: 0.5f)
            .SetUpdate(true)
            .SetLink(t.gameObject)
            .OnComplete(() =>
            {
                if (t != null) t.localScale = baseScale;
            });
    }

    public bool AreAllRequiredNodesUsed()
    {
        if (requiredNodes == null || requiredNodes.Count == 0 || exitChuteNode == null)
            return true;

        bool hasAnyValidEntry = false;
        HashSet<object> upstreamOfChute = CollectUpstreamOfChute(exitChuteNode);
        List<object> connectedNodes = CollectConnectedCircuitNodes(upstreamOfChute);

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

            if (matchedCount < needed)
                return false;
        }

        return !hasAnyValidEntry || true;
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

    private static HashSet<object> CollectUpstreamOfChute(ExitChuteNode chute)
    {
        var visited = new HashSet<object>();
        if (chute == null || chute.Inputs == null) return visited;

        var queue = new Queue<object>();
        foreach (var input in chute.Inputs)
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
}
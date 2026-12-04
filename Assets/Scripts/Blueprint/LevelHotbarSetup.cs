using System;
using UnityEngine;

[Serializable]
public struct HotbarEntry
{
    public NodeItem nodeItem;
    [Min(1)] public int amount;
}

public class LevelHotbarSetup : MonoBehaviour
{
    public static event Action<NodeItem[], int[]> OnHotbarLoaded;

    [SerializeField] private HotbarEntry[] levelNodes;

    public static (NodeItem[] items, int[] counts)? LastLoaded { get; private set; }

    void Start()
    {
        NodeItem[] items = new NodeItem[levelNodes.Length];
        int[] counts = new int[levelNodes.Length];

        for (int i = 0; i < levelNodes.Length; i++)
        {
            items[i] = levelNodes[i].nodeItem;
            counts[i] = levelNodes[i].amount;
        }

        LastLoaded = (items, counts);
        OnHotbarLoaded?.Invoke(items, counts);
    }
}
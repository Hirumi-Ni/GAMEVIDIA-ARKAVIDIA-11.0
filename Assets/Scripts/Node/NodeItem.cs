using UnityEngine;

[CreateAssetMenu(menuName = "Circuit/Node Item")]
public class NodeItem : ScriptableObject
{
    public NodeType type;
    public Sprite icon;
    [TextArea] public string tooltip;
    public CircuitNode prefab;
}
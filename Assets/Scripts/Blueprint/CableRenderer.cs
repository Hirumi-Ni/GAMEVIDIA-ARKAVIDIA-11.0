using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CableRenderer : MonoBehaviour
{
    static CableRenderer instance;

    [SerializeField] private RectTransform cableLayer;
    [SerializeField] private UIBezierCable cablePrefab;
    [SerializeField] private float cableThickness = 5f;
    [SerializeField] private Color activeColor = Color.green;
    [SerializeField] private Color inactiveColor = new Color(0.4f, 0.4f, 0.45f);
    [SerializeField] private Color previewColor = Color.white;

    private List<UIBezierCable> pool = new();
    private Port previewFrom;
    private Vector2 previewEnd;

    private void Awake() => instance = this;

    public static void BeginPreview(Port from) => instance.previewFrom = from;
    public static void MovePreview(Vector2 screenPos) { instance.previewEnd = screenPos; instance.Draw(); }
    public static void EndPreview() { instance.previewFrom = null; instance.Draw(); }
    public static void RedrawAll() { if (instance != null) instance.Draw(); }

    private void Draw()
    {
        int used = 0;
        foreach (var node in CircuitNode.All)
            foreach (var input in node.Inputs)
            {
                if (input.Source == null) continue;
                bool on = input.Source.Owner.LastOutput;
                Color col = on ? activeColor : inactiveColor;
                Place(used++, input.Source.Rect.position, input.Rect.position, col, false, on);
            }

        if (previewFrom != null) Place(used++, previewFrom.Rect.position, previewEnd, previewColor, true, true);

        for (int i = used; i < pool.Count; i++) pool[i].enabled = false;
    }

    private void Place(int index, Vector2 a, Vector2 b, Color color, bool isPreview = false, bool pulse = false)
    {
        if (index >= pool.Count)
        {
            var newCable = Instantiate(cablePrefab, cableLayer);
            newCable.raycastTarget = false;
            newCable.rectTransform.anchoredPosition = Vector2.zero;
            pool.Add(newCable);
        }

        var cable = pool[index];
        cable.enabled = true;
        cable.SetPoints(a, b, color, cableThickness, isPreview);
        cable.SetPulse(pulse);
    }
}
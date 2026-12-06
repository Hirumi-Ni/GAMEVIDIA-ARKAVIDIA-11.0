using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CableRenderer : MonoBehaviour
{
    static CableRenderer instance;

    [SerializeField] private RectTransform cableLayer;
    [SerializeField] private UIBezierCable cablePrefab;
    [SerializeField] private float cableThickness = 5f;
    [SerializeField] private Color activeColor = new Color(0.2f, 1f, 0.4f);
    [SerializeField] private Color inactiveColor = new Color(0.4f, 0.4f, 0.45f);
    [SerializeField] private Color previewColor = Color.white;

    private readonly List<UIBezierCable> pool = new();
    private Port previewFrom;
    private Vector3 previewEnd;   // world position
    private Canvas canvas;

    private void Awake()
    {
        instance = this;
        canvas = cableLayer.GetComponentInParent<Canvas>();
    }

    private void Update()
    {
        // Pengaman: preview tidak boleh tertinggal jika tombol sudah dilepas
        if (previewFrom != null
            && Mouse.current != null
            && !Mouse.current.leftButton.isPressed)
        {
            EndPreview();
        }
    }

    public static void BeginPreview(Port from)
    {
        if (instance == null) return;
        instance.previewFrom = from;
        instance.Draw();
    }

    // screenPos = PointerEventData.position (pixel layar)
    public static void MovePreview(Vector2 screenPos)
    {
        if (instance == null) return;

        var cam = instance.canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : instance.canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                instance.cableLayer, screenPos, cam, out Vector3 world))
        {
            instance.previewEnd = world;
            instance.Draw();
        }
    }

    public static void EndPreview()
    {
        if (instance == null) return;
        instance.previewFrom = null;
        instance.Draw();
    }

    public static void RedrawAll()
    {
        if (instance != null) instance.Draw();
    }

    private void Draw()
    {
        int used = 0;

        foreach (var node in CircuitNode.All)
        {
            foreach (var input in node.Inputs)
            {
                if (input == null || input.Source == null) continue;

                bool on = input.Source.Owner != null && input.Source.Owner.LastOutput;
                Color col = on ? activeColor : inactiveColor;

                Place(used++, input.Source.Rect.position, input.Rect.position, col, on, false);
            }
        }

        if (previewFrom != null)
        {
            bool on = previewFrom.Owner != null && previewFrom.Owner.LastOutput;
            Color col = on ? activeColor : previewColor;
            Place(used++, previewFrom.Rect.position, previewEnd, col, on, true);
        }

        for (int i = used; i < pool.Count; i++)
            pool[i].enabled = false;
    }

    private void Place(int index, Vector3 a, Vector3 b, Color color, bool pulse, bool isPreview)
    {
        if (index >= pool.Count)
        {
            var created = Instantiate(cablePrefab, cableLayer);
            created.raycastTarget = false;
            pool.Add(created);
        }

        var cable = pool[index];
        cable.enabled = true;
        cable.SetPoints(a, b, color, cableThickness, isPreview);
        cable.SetStyle(color, pulse);
    }
}
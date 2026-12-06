using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UIBezierCable : MaskableGraphic
{
    [SerializeField] private int segments = 20;
    [SerializeField] private float thickness = 6f;

    private static readonly int CableColorId = Shader.PropertyToID("_CableColor");
    private static readonly int ActiveId = Shader.PropertyToID("_Active");

    private Vector2 startLocal;
    private Vector2 endLocal;
    private bool isPreview;
    private Material runtimeMat;

    protected override void Awake()
    {
        base.Awake();
        runtimeMat = new Material(material);
        material = runtimeMat;
    }

    // Dipanggil dari CableRenderer: mengatur warna dasar dan kilatan listrik per kabel
    public void SetStyle(Color col, bool pulse)
    {
        if (runtimeMat == null) return;
        runtimeMat.SetColor(CableColorId, col);
        runtimeMat.SetFloat(ActiveId, pulse ? 1f : 0f);
    }

    public void SetPoints(Vector3 worldA, Vector3 worldB, Color col, float width, bool preview = false)
    {
        startLocal = transform.InverseTransformPoint(worldA);
        endLocal = transform.InverseTransformPoint(worldB);
        color = col;
        thickness = width;
        isPreview = preview;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (segments < 2) return;

        // Titik kontrol Bezier (keluar ke kanan dari Output, masuk dari kiri ke Input)
        float bend = Mathf.Max(50f, Mathf.Abs(endLocal.x - startLocal.x) * 0.5f);
        Vector2 p0 = startLocal;
        Vector2 p1 = startLocal + Vector2.right * bend;
        Vector2 p2 = isPreview ? endLocal : endLocal + Vector2.left * bend; // Ujung mengarah ke mouse saat preview
        Vector2 p3 = endLocal;

        float halfW = thickness * 0.5f;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector2 pos = EvaluateBezier(p0, p1, p2, p3, t);
            Vector2 tangent = EvaluateTangent(p0, p1, p2, p3, t).normalized;
            Vector2 normal = new Vector2(-tangent.y, tangent.x) * halfW;

            UIVertex v0 = UIVertex.simpleVert;
            v0.color = color;
            v0.position = pos - normal;
            v0.uv0 = new Vector2(t, 0f); // UV X mengalir dari 0 (Output) ke 1 (Input)

            UIVertex v1 = UIVertex.simpleVert;
            v1.color = color;
            v1.position = pos + normal;
            v1.uv0 = new Vector2(t, 1f);

            vh.AddVert(v0);
            vh.AddVert(v1);

            if (i > 0)
            {
                int idx = i * 2;
                vh.AddTriangle(idx - 2, idx - 1, idx);
                vh.AddTriangle(idx, idx - 1, idx + 1);
            }
        }
    }

    Vector2 EvaluateBezier(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
    {
        float u = 1f - t;
        return u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d;
    }

    Vector2 EvaluateTangent(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
    {
        float u = 1f - t;
        return 3f * u * u * (b - a) + 6f * u * t * (c - b) + 3f * t * t * (d - c);
    }
}
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class HeartbeatUI : Graphic
{
    public float beatSpeed = 1f;
    public float lineThickness = 2f;

    private float offset = 0f;

    void Update()
    {
        offset += Time.unscaledDeltaTime * beatSpeed;

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = rectTransform.rect;

        Color gridColor = new Color(0.15f, 0.22f, 0.17f, 1f);

        for (float x = rect.xMin; x <= rect.xMax; x += 12f)
        {
            DrawLine(vh,
                new Vector2(x, rect.yMin),
                new Vector2(x, rect.yMax),
                gridColor, 0.5f);
        }

        for (float y = rect.yMin; y <= rect.yMax; y += 12f)
        {
            DrawLine(vh,
                new Vector2(rect.xMin, y),
                new Vector2(rect.xMax, y),
                gridColor, 0.5f);
        }

        Vector2 previousPoint = Vector2.zero;

        for (int i = 0; i <= 216; i++)
        {
            float x = (float)i / 216f;

            float phase = Mathf.Repeat(x * 2f - offset, 1f);

            float y = GetHeartbeatHeight(phase);

            Vector2 point = new Vector2(
                rect.xMin + x * rect.width,
                rect.center.y + y * rect.height * 0.4f
            );

            if (i > 0)
            {
                DrawLine(vh, previousPoint, point,
                    color, lineThickness);
            }

            previousPoint = point;
        }
    }

    float GetHeartbeatHeight(float phase)
    {
        if (phase < 0.2f)
            return 0f;

        if (phase < 0.3f)
            return Mathf.Sin((phase - 0.2f) / 0.1f * Mathf.PI) * 0.2f;

        if (phase < 0.4f)
            return Mathf.Lerp(0f, -0.3f, (phase - 0.3f) / 0.1f);

        if (phase < 0.45f)
            return Mathf.Lerp(-0.3f, 1f, (phase - 0.4f) / 0.05f);

        if (phase < 0.5f)
            return Mathf.Lerp(1f, -0.8f, (phase - 0.45f) / 0.05f);

        if (phase < 0.6f)
            return Mathf.Lerp(-0.8f, 0f, (phase - 0.5f) / 0.1f);

        if (phase < 0.8f)
            return Mathf.Sin((phase - 0.6f) / 0.2f * Mathf.PI) * 0.25f;

        return 0f;
    }

    void DrawLine(VertexHelper vh, Vector2 start,
        Vector2 end, Color lineColor, float thickness)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 normal = new Vector2(
            -direction.y, direction.x
        ) * thickness / 2f;

        int index = vh.currentVertCount;

        vh.AddVert(start - normal, lineColor, Vector2.zero);
        vh.AddVert(start + normal, lineColor, Vector2.zero);
        vh.AddVert(end + normal, lineColor, Vector2.zero);
        vh.AddVert(end - normal, lineColor, Vector2.zero);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}
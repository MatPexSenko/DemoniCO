using UnityEngine;

[RequireComponent(typeof(MopBrush))]
public class MopTool : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] LayerMask surfaceLayer;      // пол, стены, мебель, но не нужен слой пятен

    [Header("Рабочая поверхность, м")]
    [SerializeField] float headWidth = 0.50f;
    [SerializeField] float headDepth = 0.15f;
    [SerializeField, Range(0.05f, 1f)] float strength = 0.55f;

    MopBrush brush;
    StainModel lastStain;
    Vector2 lastPx;
    Vector2 dir = Vector2.right;

    void Awake()
    {
        brush = GetComponent<MopBrush>();
        if (!cam) cam = Camera.main;
    }

    void Update()
    {
        if (!Input.GetMouseButton(0)) { lastStain = null; return; }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 50f, surfaceLayer) ||
            !StainModel.TryFind(hit.point, out var stain, out Vector2 px))
        { lastStain = null; return; }

        if (lastStain != stain) { lastStain = stain; lastPx = px; return; }

        Vector2 delta = px - lastPx;
        if (delta.sqrMagnitude < 0.25f) return;

        dir = Vector2.Lerp(dir, delta.normalized, 0.35f).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) + Mathf.PI * 0.5f;

        Vector2 ppm = stain.PixelsPerMeter;
        var half = new Vector2(headWidth * 0.5f * ppm.x, headDepth * 0.5f * ppm.y);

        stain.EraseSegment(lastPx, px, half, angle, strength, brush);
        lastPx = px;
    }
}
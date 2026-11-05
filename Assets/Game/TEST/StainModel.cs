using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;

public readonly struct IntRect
{
    public readonly int X, Y, W, H;
    public IntRect(int x, int y, int w, int h) { X = x; Y = y; W = w; H = h; }
    public bool IsEmpty => W <= 0 || H <= 0;
}

[RequireComponent(typeof(DecalProjector))]
public class StainModel : MonoBehaviour
{
    public const float CleanThreshold = 0.08f;
    public const float CompleteRatio  = 0.95f;

    [Header("Исходное пятно")]
    [SerializeField] Texture2D shape;             // необязательно: если пусто, пятно генерируется
    [Header("Процедурное пятно (если shape пуст)")]
    [SerializeField, Range(64, 512)] int generatedSize = 256;
    [SerializeField, Range(0.2f, 0.5f)] float blobRadius = 0.38f;   // доля от размера декали
    [SerializeField, Range(0f, 0.3f)] float edgeWobble = 0.12f;     // неровность края
    [SerializeField] float noiseScale = 3f;
    [SerializeField] int seed = 1;          // R = густота грязи, Read/Write включить

    [Header("События")]
    public UnityEvent<float> OnProgress;
    public UnityEvent OnCleaned;
    public UnityEvent OnPerfected;

    public event Action<IntRect> Changed;

    // Реестр всех пятен на сцене
    static readonly List<StainModel> all = new();
    void OnEnable()  => all.Add(this);
    void OnDisable() => all.Remove(this);

    /// Найти пятно под мировой точкой и вернуть пиксель маски
    public static bool TryFind(Vector3 world, out StainModel stain, out Vector2 px)
    {
        for (int i = 0; i < all.Count; i++)
            if (all[i].TryWorldToMask(world, out px)) { stain = all[i]; return true; }
        stain = null; px = default; return false;
    }

    public DecalProjector Projector { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int InitialArea { get; private set; }
    public int ActiveArea { get; private set; }
    public float[] Data { get; private set; }
    public Vector2 PixelsPerMeter { get; private set; }   // раздельно по осям
    public float CleanedRatio => InitialArea == 0 ? 1f : 1f - (float)ActiveArea / InitialArea;
    public bool IsCleaned => CleanedRatio >= CompleteRatio;
    public bool IsPerfect => ActiveArea == 0;

    bool cleanedFired, perfectFired;

    void Awake()
    {
        Projector = GetComponent<DecalProjector>();

        if (shape != null)
        {
            Width = shape.width; Height = shape.height;
            var px = shape.GetPixels32();
            Data = new float[Width * Height];
            for (int i = 0; i < Data.Length; i++) Data[i] = px[i].r / 255f;
        }
        else
        {
            Width = Height = generatedSize;
            Data = GenerateBlob();
        }

        ActiveArea = 0;
        for (int i = 0; i < Data.Length; i++)
            if (Data[i] > CleanThreshold) ActiveArea++;
        InitialArea = ActiveArea;

        Vector3 s = Projector.size;
        PixelsPerMeter = new Vector2(Width / s.x, Height / s.y);
    }

    float[] GenerateBlob()
    {
        var d = new float[Width * Height];
        var rng = new System.Random(seed);
        float ox = (float)rng.NextDouble() * 100f, oy = (float)rng.NextDouble() * 100f;

        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
        {
            float u = x / (Width  - 1f) - 0.5f;
            float v = y / (Height - 1f) - 0.5f;
            float dist = Mathf.Sqrt(u * u + v * v);
            float ang  = Mathf.Atan2(v, u);

            // радиус края «дышит» вокруг окружности
            float n = Mathf.PerlinNoise(ox + Mathf.Cos(ang) * noiseScale,
                oy + Mathf.Sin(ang) * noiseScale);
            float r = blobRadius * (1f + (n - 0.5f) * 2f * edgeWobble);

            // мягкий спад к краю
            float edge = 1f - Mathf.SmoothStep(r * 0.65f, r, dist);

            // густота внутри: крупные и мелкие вариации
            float inner = 0.75f
                          + 0.20f * Mathf.PerlinNoise(ox + u * 8f,  oy + v * 8f)
                          + 0.05f * Mathf.PerlinNoise(ox + u * 30f, oy + v * 30f);

            d[y * Width + x] = Mathf.Clamp01(edge * inner);
        }
        return d;
    }

    /// Мировая точка -> пиксель маски. false, если точка вне бокса декали.
    public bool TryWorldToMask(Vector3 world, out Vector2 px)
    {
        Vector3 l = transform.InverseTransformPoint(world) - Projector.pivot;
        Vector3 s = Projector.size;
        px = default;
        if (Mathf.Abs(l.x) > s.x * 0.5f || Mathf.Abs(l.y) > s.y * 0.5f ||
            Mathf.Abs(l.z) > s.z * 0.5f) return false;
        px = new Vector2((l.x / s.x + 0.5f) * Width, (l.y / s.y + 0.5f) * Height);
        return true;
    }

    public void EraseSegment(Vector2 from, Vector2 to, Vector2 halfSizePx,
                             float angle, float strength, MopBrush brush)
    {
        Vector2 d = to - from;
        float step = Mathf.Max(1f, halfSizePx.y);
        int n = Mathf.Max(1, Mathf.CeilToInt(d.magnitude / step));
        float perStamp = strength * Mathf.Min(1f, step / (2f * halfSizePx.y));

        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
        for (int i = 1; i <= n; i++)
        {
            Vector2 c = Vector2.Lerp(from, to, (float)i / n);
            var r = Stamp(c, halfSizePx, angle, perStamp, brush);
            if (r.IsEmpty) continue;
            minX = Mathf.Min(minX, r.X);       minY = Mathf.Min(minY, r.Y);
            maxX = Mathf.Max(maxX, r.X + r.W); maxY = Mathf.Max(maxY, r.Y + r.H);
        }
        if (maxX < minX) return;

        Changed?.Invoke(new IntRect(minX, minY, maxX - minX, maxY - minY));

        float ratio = CleanedRatio;
        OnProgress?.Invoke(ratio);
        if (!cleanedFired && ratio >= CompleteRatio) { cleanedFired = true; OnCleaned?.Invoke(); }
        if (!perfectFired && ActiveArea == 0)        { perfectFired = true; OnPerfected?.Invoke(); }
    }

    IntRect Stamp(Vector2 c, Vector2 half, float angle, float strength, MopBrush brush)
    {
        float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
        float ex = Mathf.Abs(cos) * half.x + Mathf.Abs(sin) * half.y;
        float ey = Mathf.Abs(sin) * half.x + Mathf.Abs(cos) * half.y;

        int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - ex));
        int x1 = Mathf.Min(Width  - 1, Mathf.CeilToInt(c.x + ex));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - ey));
        int y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(c.y + ey));
        if (x1 < x0 || y1 < y0) return default;

        for (int y = y0; y <= y1; y++)
        for (int x = x0; x <= x1; x++)
        {
            int i = y * Width + x;
            float old = Data[i];
            if (old <= 0f) continue;

            float rx = x + 0.5f - c.x, ry = y + 0.5f - c.y;
            float lx =  rx * cos + ry * sin;
            float ly = -rx * sin + ry * cos;
            if (Mathf.Abs(lx) > half.x || Mathf.Abs(ly) > half.y) continue;

            float cover = brush.Sample(lx / (2f * half.x) + 0.5f, ly / (2f * half.y) + 0.5f);
            if (cover <= 0f) continue;

            float nw = Mathf.Max(0f, old - strength * cover);
            Data[i] = nw;
            if (old > CleanThreshold && nw <= CleanThreshold) ActiveArea--;
        }
        return new IntRect(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
    }
}
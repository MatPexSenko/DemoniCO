using UnityEngine;

/// Отпечаток рабочей поверхности. Здесь живут недостатки инструмента.
public class MopBrush : MonoBehaviour
{
    [SerializeField] int seed = 1;
    [SerializeField, Range(4, 64)] int strands = 24;
    [SerializeField, Range(0f, 0.6f)] float dryChance = 0.12f;  // доля «сухих» прядей

    const int PxPerStrand = 4, Depth = 16;
    float[] coverage;
    int w, h;

    void Awake() => Rebuild();

    [ContextMenu("Rebuild")]
    public void Rebuild()
    {
        var rng = new System.Random(seed);
        w = strands * PxPerStrand; h = Depth;
        coverage = new float[w * h];

        for (int s = 0; s < strands; s++)
        {
            float power = rng.NextDouble() < dryChance ? 0f : 0.55f + 0.45f * (float)rng.NextDouble();
            for (int dx = 0; dx < PxPerStrand; dx++)
            for (int y = 0; y < h; y++)
            {
                float t = Mathf.Abs(y / (h - 1f) - 0.5f) * 2f;
                float edge = 1f - t * t * t;                    // мягкий край по глубине
                float gap  = dx == 0 ? 0.4f : 1f;               // щель между прядями
                float noise = 0.85f + 0.15f * (float)rng.NextDouble();
                coverage[y * w + s * PxPerStrand + dx] = power * edge * gap * noise;
            }
        }
    }

    public float Sample(float u, float v)
    {
        int x = Mathf.Clamp((int)(u * w), 0, w - 1);
        int y = Mathf.Clamp((int)(v * h), 0, h - 1);
        return coverage[y * w + x];
    }
}
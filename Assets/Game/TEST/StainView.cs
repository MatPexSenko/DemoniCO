using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(StainModel), typeof(DecalProjector))]
public class StainView : MonoBehaviour
{
    [SerializeField] Texture2D dirtAlbedo;

    StainModel model;
    Texture2D maskTex;
    Material mat;
    byte[] bytes;
    static readonly int MaskId = Shader.PropertyToID("_Mask");
    static readonly int DirtId = Shader.PropertyToID("_DirtTex");

    void Start()
    {
        model = GetComponent<StainModel>();
        var projector = GetComponent<DecalProjector>();
        int w = model.Width, h = model.Height;

        bytes = new byte[w * h];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = (byte)(Mathf.Clamp01(model.Data[i]) * 255f);

        maskTex = new Texture2D(w, h, TextureFormat.R8, false)
            { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        maskTex.SetPixelData(bytes, 0);
        maskTex.Apply(false);

        // у каждого пятна свой инстанс материала
        mat = new Material(projector.material);
        mat.SetTexture(MaskId, maskTex);
        if (dirtAlbedo) mat.SetTexture(DirtId, dirtAlbedo);
        projector.material = mat;

        model.Changed += OnChanged;
    }

    void OnDestroy()
    {
        if (model) model.Changed -= OnChanged;
        if (maskTex) Destroy(maskTex);
        if (mat) Destroy(mat);
    }

    void OnChanged(IntRect r)
    {
        var data = model.Data;
        int w = model.Width;
        for (int y = r.Y; y < r.Y + r.H; y++)
        for (int x = r.X; x < r.X + r.W; x++)
        {
            int i = y * w + x;
            bytes[i] = (byte)(Mathf.Clamp01(data[i]) * 255f);
        }
        maskTex.SetPixelData(bytes, 0);
        maskTex.Apply(false);
    }
}
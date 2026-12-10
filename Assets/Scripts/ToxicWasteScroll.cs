using UnityEngine;

public class ToxicRiverScroll : MonoBehaviour
{
    [Tooltip("Name of the river plane GameObject in the scene.")]
    [SerializeField] private string targetObjectName = "ToxicWaste";

    [Tooltip("Scroll speed along X (sideways) and Y (lengthwise flow).")]
    [SerializeField] private Vector2 scrollSpeed = new Vector2(0f, -2f);

    [Tooltip("Texture tiling multiplier along X and Y.")]
    [SerializeField] private Vector2 textureTiling = new Vector2(1f, 20f);

    private Renderer _targetRenderer;
    private Material _runtimeMaterial;
    private Vector2 _offset;

    private void Awake()
    {
        GameObject targetObj = gameObject.name == targetObjectName
            ? gameObject
            : GameObject.Find(targetObjectName);

        if (targetObj == null)
        {
            Debug.LogWarning($"ToxicRiverScroll: Could not find GameObject named '{targetObjectName}'.");
            return;
        }

        _targetRenderer = targetObj.GetComponent<Renderer>();
        if (_targetRenderer == null)
        {
            Debug.LogWarning($"ToxicRiverScroll: '{targetObjectName}' has no Renderer component.");
            return;
        }

        _runtimeMaterial = _targetRenderer.material;

        if (_runtimeMaterial.mainTexture == null)
        {
            _runtimeMaterial.mainTexture = CreateNoiseTexture(128);
        }

        ApplyTiling();
    }

    private void OnValidate()
    {
        if (_runtimeMaterial != null)
        {
            ApplyTiling();
        }
    }

    private void Update()
    {
        if (_runtimeMaterial == null)
            return;

        _offset += scrollSpeed * Time.deltaTime;
        _offset.x = Mathf.Repeat(_offset.x, 1f);
        _offset.y = Mathf.Repeat(_offset.y, 1f);

        _runtimeMaterial.mainTextureOffset = _offset;

        if (_runtimeMaterial.HasProperty("_BaseMap"))
        {
            _runtimeMaterial.SetTextureOffset("_BaseMap", _offset);
        }
    }

    private void ApplyTiling()
    {
        if (_runtimeMaterial == null)
            return;

        _runtimeMaterial.mainTextureScale = textureTiling;

        if (_runtimeMaterial.HasProperty("_BaseMap"))
        {
            _runtimeMaterial.SetTextureScale("_BaseMap", textureTiling);
        }
    }

    private static Texture2D CreateNoiseTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };

        float scale = 6f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (float)x / size * scale;
                float ny = (float)y / size * scale;
                float n = Mathf.PerlinNoise(nx, ny);
                float alpha = Mathf.Clamp01(Mathf.Lerp(0.35f, 1f, n));
                tex.SetPixel(x, y, new Color(n, n, n, alpha));
            }
        }

        tex.Apply();
        return tex;
    }
}
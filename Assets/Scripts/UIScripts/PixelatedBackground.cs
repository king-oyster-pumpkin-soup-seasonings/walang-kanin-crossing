using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class PixelatedBackground : MonoBehaviour
{
    [Range(2, 64)]
    [SerializeField] private int pixelSize = 12;
    [SerializeField] private Color tintColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    [SerializeField] private CanvasGroup panelGroup;

    private RawImage rawImage;
    private Texture2D pixelatedTexture;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        if (panelGroup == null)
        {
            panelGroup = GetComponentInParent<CanvasGroup>();
        }
    }

    private void OnEnable()
    {
        StartCoroutine(Capture());
    }

    private void OnDestroy()
    {
        if (pixelatedTexture != null)
        {
            Destroy(pixelatedTexture);
        }
    }

    private IEnumerator Capture()
    {
        if (panelGroup != null)
        {
            panelGroup.alpha = 0f;
        }

        yield return new WaitForEndOfFrame();

        // Read the current screen pixels (with this panel hidden)
        int w = Screen.width;
        int h = Screen.height;
        Texture2D screen = new Texture2D(w, h, TextureFormat.RGB24, false);
        RenderTexture.active = null;
        screen.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        screen.Apply();

        // Shrink the texture so Unity stretches it into chunky pixels
        int smallW = Mathf.Max(1, w / pixelSize);
        int smallH = Mathf.Max(1, h / pixelSize);

        if (pixelatedTexture != null)
        {
            Destroy(pixelatedTexture);
        }

        pixelatedTexture = new Texture2D(smallW, smallH, TextureFormat.RGB24, false);
        pixelatedTexture.filterMode = FilterMode.Point;

        Color32[] src = screen.GetPixels32();
        Color32[] dst = new Color32[smallW * smallH];

        for (int y = 0; y < smallH; y++)
        {
            for (int x = 0; x < smallW; x++)
            {
                int srcX = Mathf.Min(w - 1, x * pixelSize);
                int srcY = Mathf.Min(h - 1, y * pixelSize);
                dst[y * smallW + x] = src[srcY * w + srcX];
            }
        }

        pixelatedTexture.SetPixels32(dst);
        pixelatedTexture.Apply();
        Destroy(screen);

        rawImage.texture = pixelatedTexture;
        rawImage.color = tintColor;

        if (panelGroup != null)
        {
            panelGroup.alpha = 1f;
        }
    }
}

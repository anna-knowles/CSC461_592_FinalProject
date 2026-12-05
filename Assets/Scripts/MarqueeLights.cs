using UnityEngine;
using UnityEngine.UI;

// Put this on an empty UI object that fills QuestionCanvas (stretch anchors, all offsets 0).
// On Play it builds round bulbs around the edge and flashes them in an alternating chase.

public class MarqueeLights : MonoBehaviour
{
    [Header("Layout")]
    public int bulbsAcross = 20;       // along the top and bottom
    public int bulbsDown = 11;         // along each side
    public float bulbSize = 36f;       // canvas units
    public float margin = 40f;         // how far outside the canvas edge the bulbs sit

    [Header("Look")]
    public Color onColor = new Color(1f, 0.85f, 0.2f);
    public Color offColor = new Color(0.3f, 0.2f, 0.02f);

    [Header("Flash")]
    public float interval = 0.5f;      // seconds between steps
    public bool flashing = true;

    Image[] bulbs;
    float timer;
    int step;

    void Start()
    {
        Build();
        Refresh();
    }

    void Update()
    {
        if (!flashing || bulbs == null) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            step++;
            Refresh();
        }
    }

    // Other scripts can call this later, e.g. green for correct, red for wrong
    public void SetColors(Color on, Color off)
    {
        onColor = on;
        offColor = off;
        Refresh();
    }

    void Build()
    {
        var rt = (RectTransform)transform;
        float hx = rt.rect.width / 2f + margin;
        float hy = rt.rect.height / 2f + margin;

        int total = 2 * (bulbsAcross + bulbsDown);
        bulbs = new Image[total];
        Sprite circle = MakeCircle();
        int n = 0;

        // top edge, left to right
        for (int i = 0; i < bulbsAcross; i++)
            bulbs[n++] = MakeBulb(circle, new Vector2(-hx + 2f * hx * i / bulbsAcross, hy));
        // right edge, top to bottom
        for (int i = 0; i < bulbsDown; i++)
            bulbs[n++] = MakeBulb(circle, new Vector2(hx, hy - 2f * hy * i / bulbsDown));
        // bottom edge, right to left
        for (int i = 0; i < bulbsAcross; i++)
            bulbs[n++] = MakeBulb(circle, new Vector2(hx - 2f * hx * i / bulbsAcross, -hy));
        // left edge, bottom to top
        for (int i = 0; i < bulbsDown; i++)
            bulbs[n++] = MakeBulb(circle, new Vector2(-hx, -hy + 2f * hy * i / bulbsDown));
    }

    Image MakeBulb(Sprite sprite, Vector2 pos)
    {
        var go = new GameObject("Bulb", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        var r = (RectTransform)go.transform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(bulbSize, bulbSize);
        r.anchoredPosition = pos;

        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    void Refresh()
    {
        for (int i = 0; i < bulbs.Length; i++)
            bulbs[i].color = ((i + step) % 2 == 0) ? onColor : offColor;
    }

    // Draws a white circle with a soft edge, so no sprite asset is needed
    Sprite MakeCircle()
    {
        int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        float r = size / 2f;
        var center = new Vector2(r, r);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                float a = Mathf.Clamp01(r - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }
}
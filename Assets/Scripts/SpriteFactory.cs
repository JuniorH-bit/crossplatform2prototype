using UnityEngine;

public static class SpriteFactory
{
    private static Sprite square;
    private static Sprite circle;
    private static Sprite triangle;

    public static Sprite Square
    {
        get
        {
            if (square == null) square = MakeSquare();
            return square;
        }
    }

    public static Sprite Circle
    {
        get
        {
            if (circle == null) circle = MakeShape(true);
            return circle;
        }
    }

    public static Sprite Triangle
    {
        get
        {
            if (triangle == null) triangle = MakeShape(false);
            return triangle;
        }
    }

    private static Sprite MakeSquare()
    {
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        tex.hideFlags = HideFlags.HideAndDontSave; 

        Sprite s = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        s.hideFlags = HideFlags.HideAndDontSave;
        return s;
    }

    private static Sprite MakeShape(bool isCircle)
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha;
                if (isCircle)
                {
                    float dx = x + 0.5f - half;
                    float dy = y + 0.5f - half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    alpha = Mathf.Clamp01(half - dist); // 1px soft edge
                }
                else
                {
                    float t = (y + 0.5f) / size;            
                    float halfWidth = (1f - t) * half;      
                    float dx = Mathf.Abs(x + 0.5f - half);
                    alpha = Mathf.Clamp01(halfWidth - dx);
                }

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;

        Sprite s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        s.hideFlags = HideFlags.HideAndDontSave;
        return s;
    }
}

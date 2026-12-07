using UnityEngine;

// 接到錢幣時飄出來的 "+1000" 文字
// 特點：彈出放大 → 縮回 → 往上飄 → 淡出；有黑色陰影比較清楚；永遠面向攝影機
public class FloatingText : MonoBehaviour
{
    public float riseSpeed = 1.6f;
    public float lifeTime = 1.0f;

    TextMesh textMesh;
    TextMesh shadow;
    Color color;
    float baseScale;
    float t;

    // size：文字大小倍率 (金幣用大一點)
    public static void Create(string text, Vector3 position, Color color, float size = 1f)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var go = new GameObject("FloatingText");
        go.transform.position = position;
        var tm = MakeText(go, font, text, color);

        // 陰影：同樣的字，黑色，稍微往右下、往後一點
        var sh = new GameObject("Shadow");
        sh.transform.SetParent(go.transform, false);
        sh.transform.localPosition = new Vector3(0.06f, -0.06f, 0.02f);
        var shTm = MakeText(sh, font, text, new Color(0, 0, 0, 0.7f));

        var ft = go.AddComponent<FloatingText>();
        ft.textMesh = tm;
        ft.shadow = shTm;
        ft.color = color;
        ft.baseScale = size;
        go.transform.localScale = Vector3.zero; // 從 0 彈出來
    }

    static TextMesh MakeText(GameObject go, Font font, string text, Color color)
    {
        var tm = go.AddComponent<TextMesh>();
        tm.font = font;
        tm.text = text;
        tm.fontSize = 80;
        tm.characterSize = 0.1f;
        tm.fontStyle = FontStyle.Bold;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = color;
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        return tm;
    }

    void Update()
    {
        this.t += Time.deltaTime;
        if (Camera.main != null) transform.rotation = Camera.main.transform.rotation; // 面向攝影機

        // 前 0.15 秒彈出放大到 1.5 倍，再縮回 1 倍
        float pop = this.t < 0.15f
            ? Mathf.Lerp(0f, 1.5f, this.t / 0.15f)
            : Mathf.Lerp(1.5f, 1f, Mathf.Clamp01((this.t - 0.15f) / 0.15f));
        transform.localScale = Vector3.one * this.baseScale * pop;

        // 往上飄
        transform.Translate(0, this.riseSpeed * Time.deltaTime, 0, Space.World);

        // 後半段淡出
        float a = Mathf.Clamp01((this.lifeTime - this.t) / (this.lifeTime * 0.5f));
        Color c = this.color; c.a = a;
        this.textMesh.color = c;
        this.shadow.color = new Color(0, 0, 0, 0.7f * a);

        if (this.t >= this.lifeTime) Destroy(gameObject);
    }
}

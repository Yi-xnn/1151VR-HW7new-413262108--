using UnityEngine;

// 掉落物 (金幣 / 銀幣 / 銅幣)
// 1. 不使用 physics，由上往下掉落
// 2. 地上有「落點標記」，越接近地面標記越大，玩家才知道要跑去哪裡
// 3. 掉落到一定距離 (fallDistance) 就縮小消失；掉出畫面也會 Destroy
// 4. 用 3D 距離做碰撞偵測 (d < r1 + r2，兩個球體)，被角色接住時觸發事件
public class CoinController : MonoBehaviour
{
    public int value = 10;                   // 這枚錢幣的價值 (金1000 / 銀100 / 銅10)
    public Color effectColor = Color.yellow; // 接到時特效 / 文字的顏色
    public float dropSpeed = 3f;             // 每秒掉落距離 (由 Factory 設定)
    public float fallDistance = 11.7f;       // 掉落多少距離後消失
    public float radius = 0.4f;              // 錢幣的碰撞半徑 (r1)
    public float spinSpeed = 180f;           // 旋轉速度 (純視覺效果)
    public GameObject markerPrefab;          // 地上的落點標記

    static PlayerController player; // 所有錢幣共用，不用每枚都去 Find
    static Camera cam;

    float startY;
    bool vanishing;
    float vanishTime;
    Vector3 baseScale;
    Transform marker;

    const float VanishDuration = 0.25f;

    void Start()
    {
        if (player == null) player = FindAnyObjectByType<PlayerController>();
        if (cam == null) cam = Camera.main;
        this.startY = transform.position.y;
        this.baseScale = transform.localScale;

        // 在正下方的地面放一個落點標記
        if (this.markerPrefab != null)
        {
            Vector3 p = transform.position;
            this.marker = Instantiate(this.markerPrefab, new Vector3(p.x, 0.03f, p.z), Quaternion.identity).transform;
            UpdateMarker();
        }
    }

    void OnDestroy()
    {
        if (this.marker != null) Destroy(this.marker.gameObject); // 錢幣消失，標記也一起消失
    }

    void Update()
    {
        // 已經掉到指定距離：縮小後消失
        if (this.vanishing)
        {
            this.vanishTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(this.baseScale, Vector3.zero, this.vanishTime / VanishDuration);
            if (this.vanishTime >= VanishDuration) Destroy(gameObject);
            return;
        }

        // 掉落 (乘上 Time.deltaTime，讓不同幀率速度一致)
        transform.Translate(0, -this.dropSpeed * Time.deltaTime, 0, Space.World);
        transform.Rotate(0, this.spinSpeed * Time.deltaTime, 0, Space.World);
        UpdateMarker();

        // 掉落到一定距離就消失
        if (this.startY - transform.position.y >= this.fallDistance)
        {
            this.vanishing = true;
            return;
        }

        // 保險：掉出畫面就 Destroy
        if (cam != null && cam.WorldToViewportPoint(transform.position).y < -0.1f)
        {
            Destroy(gameObject);
            return;
        }

        // 碰撞偵測：兩個球心的 3D 距離 d 小於 r1 + r2 就算接住
        if (player == null) return;
        float d = (transform.position - player.CatchCenter).magnitude;
        if (d < this.radius + player.catchRadius)
        {
            player.CatchCoin(this); // 通知角色 → 角色再通知導演
            Destroy(gameObject);
        }
    }

    // 落點標記：錢幣越低，標記越大
    void UpdateMarker()
    {
        if (this.marker == null) return;
        float t = Mathf.Clamp01(1 - transform.position.y / this.startY); // 0 = 剛出生, 1 = 到地面
        float size = this.radius * 2f * Mathf.Lerp(0.3f, 1.2f, t);
        this.marker.localScale = new Vector3(size, 0.01f, size);
    }
}

using UnityEngine;
using UnityEngine.InputSystem; // 新版 Input System

// 3D 角色 (小雞)：用 WASD 或方向鍵在 3D 場地上前後左右移動
// 接住錢幣時：播放音效、特效、跳一下，並通知導演加分
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    public float moveSpeed = 8f;       // 最高速度
    public float acceleration = 45f;   // 加速度 (讓移動比較滑順)
    public float turnSpeed = 12f;      // 轉身速度

    [Header("場地範圍")]
    public float limitX = 7f;          // 左右範圍 (-7 ~ 7)
    public float minZ = -2.5f;         // 最前面 (靠近攝影機)
    public float maxZ = 6.5f;          // 最後面

    [Header("碰撞")]
    public float catchRadius = 1.0f;                       // 角色的碰撞半徑 (r2)
    public Vector3 catchOffset = new Vector3(0, 1.15f, 0); // 碰撞中心 (身體中間)

    [Header("外觀 / 效果")]
    public Transform model;              // 要做動畫的模型 (子物件)
    public GameObject catchEffectPrefab; // 接到錢幣的粒子特效

    [Header("音效")]
    public AudioClip coinSE;  // 銀幣、銅幣
    public AudioClip goldSE;  // 金幣

    GameDirector director;
    AudioSource aud;
    Vector3 velocity;       // 目前速度 (x = 左右, z = 前後)
    float yaw;              // 小雞面向的角度
    float bobTime;
    float hopTimer;
    int result; // 0 = 遊戲中, 1 = 成功, -1 = 失敗
    Vector3 modelPos, modelScale;

    const float HopDuration = 0.25f;

    public Vector3 CatchCenter => transform.position + catchOffset;

    void Awake()
    {
        this.aud = GetComponent<AudioSource>();
        this.director = FindAnyObjectByType<GameDirector>();
        if (this.model != null)
        {
            this.modelPos = this.model.localPosition;
            this.modelScale = this.model.localScale;
        }
    }

    void Update()
    {
        // 讀鍵盤：x = 左右, z = 前後 (選單裡沒有導演 → 不能動，只播待機動畫)
        Vector3 input = Vector3.zero;
        if (this.director != null && this.director.IsPlaying && Keyboard.current != null)
        {
            var kb = Keyboard.current;
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) input.x -= 1;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) input.x += 1;
            if (kb.upArrowKey.isPressed || kb.wKey.isPressed) input.z += 1;
            if (kb.downArrowKey.isPressed || kb.sKey.isPressed) input.z -= 1;
        }
        if (input.sqrMagnitude > 1) input.Normalize(); // 斜走不會比較快

        // 平滑加速 / 減速
        this.velocity = Vector3.MoveTowards(this.velocity, input * this.moveSpeed, this.acceleration * Time.deltaTime);

        // 移動並限制在場地內
        Vector3 p = transform.position + this.velocity * Time.deltaTime;
        if (Mathf.Abs(p.x) > this.limitX) { p.x = Mathf.Clamp(p.x, -this.limitX, this.limitX); this.velocity.x = 0; }
        if (p.z < this.minZ || p.z > this.maxZ) { p.z = Mathf.Clamp(p.z, this.minZ, this.maxZ); this.velocity.z = 0; }
        transform.position = p;

        Animate();
    }

    // 可愛的小動畫：轉向移動方向、走路彈跳、前傾、接到錢幣跳一下
    void Animate()
    {
        if (this.model == null) return;

        float speed01 = this.velocity.magnitude / this.moveSpeed;

        // 轉身：移動時面向移動方向，停下來時轉回來面向攝影機
        // 模型的正面是 -Z，所以角度用 atan2(-x, -z)
        float targetYaw = 0;
        if (speed01 > 0.1f && this.result == 0)
            targetYaw = Mathf.Atan2(-this.velocity.x, -this.velocity.z) * Mathf.Rad2Deg;
        this.yaw = Mathf.LerpAngle(this.yaw, targetYaw, this.turnSpeed * Time.deltaTime);

        // 彈跳
        this.bobTime += Time.deltaTime * Mathf.Lerp(4f, 14f, speed01);
        float bob = Mathf.Abs(Mathf.Sin(this.bobTime)) * Mathf.Lerp(0.04f, 0.15f, speed01);

        // 接到錢幣跳一下
        this.hopTimer = Mathf.Max(0, this.hopTimer - Time.deltaTime);
        float hop = Mathf.Sin(this.hopTimer / HopDuration * Mathf.PI) * 0.35f;

        float squash = Mathf.Sin(this.bobTime * 2f) * 0.04f;
        if (this.result == 1) // 成功：一直開心地跳
        {
            hop = Mathf.Abs(Mathf.Sin(Time.time * 8f)) * 0.5f;
        }
        else if (this.result == -1) // 失敗：垂頭喪氣
        {
            squash = 0.12f;
            bob = 0;
        }

        this.model.localPosition = this.modelPos + Vector3.up * (bob + hop);
        this.model.localScale = new Vector3(
            this.modelScale.x * (1 + squash),
            this.modelScale.y * (1 - squash),
            this.modelScale.z * (1 + squash));
        // 先轉向，再往前傾 (跑越快傾越多)
        this.model.localRotation = Quaternion.Euler(0, this.yaw, 0) * Quaternion.Euler(-speed01 * 12f, 0, 0);
    }

    // 被錢幣呼叫：角色接住錢幣 → 播放音效 / 特效 → 通知導演更新分數
    public void CatchCoin(CoinController coin)
    {
        this.aud.PlayOneShot(coin.value >= 1000 ? this.goldSE : this.coinSE);
        this.hopTimer = HopDuration;

        // 錢幣越值錢，特效越大：金 1.8 倍、銀 1.3 倍、銅 1 倍
        float power = coin.value >= 1000 ? 1.8f : coin.value >= 100 ? 1.3f : 1f;

        Vector3 pos = coin.transform.position;
        if (this.catchEffectPrefab != null)
        {
            GameObject fx = Instantiate(this.catchEffectPrefab, pos, Quaternion.identity);
            var ps = fx.GetComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = coin.effectColor;
            main.startSizeMultiplier *= power;
            main.startSpeedMultiplier *= power;
            ps.Emit(Mathf.RoundToInt((power - 1f) * 50)); // 金幣多噴 40 顆、銀幣多噴 15 顆
            Destroy(fx, 1.5f);
        }
        string label = "+" + coin.value + (coin.value >= 1000 ? "!" : "");
        FloatingText.Create(label, pos + new Vector3(0, 0.8f, 0), coin.effectColor, power);

        if (this.director != null) this.director.AddMoney(coin.value);
    }

    // 導演在遊戲結束時呼叫
    public void ShowResult(bool success)
    {
        this.result = success ? 1 : -1;
    }
}

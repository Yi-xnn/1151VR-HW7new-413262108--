using UnityEngine;

// 產生器 (Factory)：每隔一定時間，在場地上空的隨機位置 (左右 + 前後) 產生錢幣
// 最後幾秒由導演呼叫 StartFever()，進入「瘋狂灑幣」模式
public class CoinFactory : MonoBehaviour
{
    [Header("錢幣 Prefab")]
    public GameObject goldPrefab;    // 金幣 1000 元
    public GameObject silverPrefab;  // 銀幣 100 元
    public GameObject copperPrefab;  // 銅幣 10 元

    [Header("可調整參數")]
    public float interval = 0.8f;    // Interval：產生間隔 (秒)
    public float speed = 3f;         // Speed：掉落速度 (每秒)
    [Range(0, 1)] public float goldRate = 0.1f;    // Rate：金幣機率
    [Range(0, 1)] public float silverRate = 0.3f;  // Rate：銀幣機率 (其餘為銅幣)

    [Header("難度漸增")]
    public float speedUpPerSecond = 0.03f; // 每秒增加的掉落速度
    public float maxSpeed = 6f;

    [Header("瘋狂灑幣 (Fever)")]
    public float feverInterval = 0.15f;            // 瘋狂時的產生間隔
    public int feverCoinsPerSpawn = 2;             // 每次產生幾枚
    [Range(0, 1)] public float feverGoldRate = 0.25f;
    [Range(0, 1)] public float feverSilverRate = 0.4f;

    [Header("產生位置")]
    public float spawnY = 12f;
    public float minX = -7f;
    public float maxX = 7f;
    public float minZ = -2.5f;   // 3D：前後範圍
    public float maxZ = 6.5f;

    public bool IsFever { get; private set; }

    float delta = 0;
    float currentSpeed;

    void Start()
    {
        this.currentSpeed = this.speed;
    }

    public void SetParameter(float interval, float speed, float goldRate, float silverRate)
    {
        this.interval = interval;
        this.speed = this.currentSpeed = speed;
        this.goldRate = goldRate;
        this.silverRate = silverRate;
    }

    // 導演呼叫：套用關卡設定
    public void ApplyLevel(LevelData lv)
    {
        this.interval = lv.interval;
        this.speed = this.currentSpeed = lv.speed;
        this.goldRate = lv.goldRate;
        this.silverRate = lv.silverRate;
        this.speedUpPerSecond = lv.speedUpPerSecond;
        this.maxSpeed = lv.maxSpeed;
        this.feverInterval = lv.feverInterval;
        this.feverCoinsPerSpawn = lv.feverCoinsPerSpawn;
        this.feverGoldRate = lv.feverGoldRate;
        this.feverSilverRate = lv.feverSilverRate;
    }

    // 導演呼叫：開始瘋狂灑幣
    public void StartFever()
    {
        IsFever = true;
        this.delta = this.feverInterval; // 馬上開始灑
    }

    void Update()
    {
        this.currentSpeed = Mathf.Min(this.maxSpeed, this.currentSpeed + this.speedUpPerSecond * Time.deltaTime);

        float nowInterval = IsFever ? this.feverInterval : this.interval;
        this.delta += Time.deltaTime;
        if (this.delta >= nowInterval)
        {
            this.delta = 0;
            int count = IsFever ? this.feverCoinsPerSpawn : 1;
            for (int i = 0; i < count; i++)
            {
                Spawn();
            }
        }
    }

    void Spawn()
    {
        float gRate = IsFever ? this.feverGoldRate : this.goldRate;
        float sRate = IsFever ? this.feverSilverRate : this.silverRate;

        // 依機率決定要產生哪一種錢幣
        float dice = Random.value;
        GameObject prefab;
        if (dice < gRate) prefab = this.goldPrefab;
        else if (dice < gRate + sRate) prefab = this.silverPrefab;
        else prefab = this.copperPrefab;

        float x = Random.Range(this.minX, this.maxX);                 // 左右隨機
        float z = Random.Range(this.minZ, this.maxZ);                 // 前後隨機 (3D)
        float y = this.spawnY + (IsFever ? Random.Range(0f, 2f) : 0); // 瘋狂時高度錯開，不會排成一直線
        GameObject coin = Instantiate(prefab, new Vector3(x, y, z), prefab.transform.rotation);
        CoinController cc = coin.GetComponent<CoinController>();
        cc.dropSpeed = this.currentSpeed;
        cc.fallDistance += y - this.spawnY; // 生得比較高就多掉一點，一樣掉到地面才消失
    }
}

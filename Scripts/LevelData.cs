using UnityEngine;

// 關卡資料 (ScriptableObject)：每個關卡是一個 .asset 檔，放在 Assets/Levels
// 建立方式：Project 視窗按右鍵 → Create → CH8 → Level Data
[CreateAssetMenu(fileName = "Level", menuName = "CH8/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("顯示")]
    public string levelName = "NORMAL";       // 關卡名稱
    public Color themeColor = new Color(1f, 0.6f, 0.2f); // 選單按鈕顏色

    [Header("規則")]
    public float timeLimit = 60f;     // 遊戲時間
    public int targetMoney = 5000;    // 成功條件

    [Header("錢幣產生 (Factory)")]
    public float interval = 0.8f;     // 產生間隔
    public float speed = 3f;          // 初始掉落速度
    [Range(0, 1)] public float goldRate = 0.1f;
    [Range(0, 1)] public float silverRate = 0.3f;
    public float speedUpPerSecond = 0.03f;
    public float maxSpeed = 6f;

    [Header("瘋狂灑幣")]
    public float feverTime = 10f;
    public float feverInterval = 0.15f;
    public int feverCoinsPerSpawn = 2;
    [Range(0, 1)] public float feverGoldRate = 0.25f;
    [Range(0, 1)] public float feverSilverRate = 0.4f;

    // 存檔用的 key (最高分、是否過關)
    public string BestKey => "best_" + name;
    public string ClearKey => "clear_" + name;
}

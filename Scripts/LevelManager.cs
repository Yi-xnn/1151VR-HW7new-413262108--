using UnityEngine;
using UnityEngine.SceneManagement;

// 在場景之間傳遞「選了哪一關」
// static 變數在切換場景時不會被清掉，所以選單選的關卡可以帶到遊戲場景
public static class LevelManager
{
    public const string MenuScene = "MenuScene";
    public const string GameScene = "GameScene";

    public static LevelData Current;   // 目前選的關卡

    // 選單按下關卡按鈕時呼叫
    public static void StartLevel(LevelData level)
    {
        Current = level;
        SceneManager.LoadScene(GameScene);
    }

    public static void BackToMenu()
    {
        SceneManager.LoadScene(MenuScene);
    }

    // 讀取 / 儲存最高分 (PlayerPrefs 會存在電腦裡，關掉遊戲也不會消失)
    public static int GetBest(LevelData level) => PlayerPrefs.GetInt(level.BestKey, 0);
    public static bool IsCleared(LevelData level) => PlayerPrefs.GetInt(level.ClearKey, 0) == 1;

    public static void SaveResult(LevelData level, int money, bool success)
    {
        if (level == null) return;
        if (money > GetBest(level)) PlayerPrefs.SetInt(level.BestKey, money);
        if (success) PlayerPrefs.SetInt(level.ClearKey, 1);
        PlayerPrefs.Save();
    }
}

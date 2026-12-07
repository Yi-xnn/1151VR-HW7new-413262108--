using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// 選單：顯示每個關卡的名稱、目標、最高分，按下按鈕進入關卡
public class MenuController : MonoBehaviour
{
    [Header("關卡 (順序 = 按鈕順序)")]
    public LevelData[] levels;

    [Header("每個關卡按鈕上的東西 (跟 levels 一樣順序)")]
    public Text[] nameTexts;     // 關卡名稱
    public Text[] infoTexts;     // 目標 + 時間
    public Text[] bestTexts;     // 最高分
    public Image[] buttonImages; // 按鈕底色

    [Header("音效 / 音樂")]
    public AudioClip bgm;
    [Range(0, 1)] public float bgmVolume = 0.35f;
    public AudioClip clickSE;

    AudioSource aud;

    void Start()
    {
        this.aud = GetComponent<AudioSource>();
        if (this.bgm != null)
        {
            var music = gameObject.AddComponent<AudioSource>();
            music.clip = this.bgm;
            music.loop = true;
            music.volume = this.bgmVolume;
            music.pitch = 0.9f; // 選單音樂放慢一點，比較悠閒
            music.Play();
        }
        RefreshButtons();
    }

    // 把關卡資料和最高分填到按鈕上
    void RefreshButtons()
    {
        for (int i = 0; i < this.levels.Length; i++)
        {
            LevelData lv = this.levels[i];
            bool clear = LevelManager.IsCleared(lv);
            if (i < this.nameTexts.Length) this.nameTexts[i].text = (clear ? "* " : "") + lv.levelName + (clear ? " *" : "");
            if (i < this.infoTexts.Length) this.infoTexts[i].text = "$" + lv.targetMoney + "  /  " + lv.timeLimit + "s";
            if (i < this.bestTexts.Length) this.bestTexts[i].text = "Best $" + LevelManager.GetBest(lv);
            if (i < this.buttonImages.Length) this.buttonImages[i].color = lv.themeColor;
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        // 1 / 2 / 3 選關
        if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) SelectLevel(0);
        if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) SelectLevel(1);
        if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) SelectLevel(2);
        // Delete 鍵：清除紀錄
        if (kb.deleteKey.wasPressedThisFrame) ResetRecords();
    }

    // 關卡按鈕呼叫 (參數 = 第幾關，從 0 開始)
    public void SelectLevel(int index)
    {
        if (index < 0 || index >= this.levels.Length) return;
        if (this.aud != null && this.clickSE != null) this.aud.PlayOneShot(this.clickSE);
        LevelManager.StartLevel(this.levels[index]);
    }

    // 清除最高分紀錄
    public void ResetRecords()
    {
        foreach (var lv in this.levels)
        {
            PlayerPrefs.DeleteKey(lv.BestKey);
            PlayerPrefs.DeleteKey(lv.ClearKey);
        }
        PlayerPrefs.Save();
        RefreshButtons();
    }
}

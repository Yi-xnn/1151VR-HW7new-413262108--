using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 導演：讀取關卡設定、開場倒數、更新 UI、接收角色通知更新分數、
//       得分特效、判斷成功 / 失敗、時間結束後停止遊戲
[RequireComponent(typeof(AudioSource))]
public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public Text moneyText;      // 持有金錢 Money
    public Text timerText;      // 倒數時間 Timer
    public Text goalText;       // 目標金額
    public Image goalFill;      // 目標進度條
    public GameObject resultPanel;
    public Text resultText;     // SUCCESS / FAILED
    public Text resultDetail;

    [Header("開場 (操作說明 + 倒數)")]
    public GameObject startPanel;   // 開場畫面 (操作說明)
    public Text startInfoText;      // 這一關的目標 (例如 Goal $5000 in 60s)
    public Text countdownText;      // 3 / 2 / 1 / GO!
    public float countdownTime = 3f;

    [Header("得分特效")]
    public Text gainText;       // 金錢旁邊的 "+1000"
    public Image flashImage;    // 接到金幣時全畫面閃一下
    public float shakePower = 0.25f; // 接到金幣時攝影機晃動

    [Header("關卡")]
    public LevelData defaultLevel;   // 直接從這個場景按 Play 時使用的關卡

    [Header("遊戲設定 (會被關卡資料覆蓋)")]
    public float timeLimit = 60f;    // 遊戲時間 (秒)
    public int targetMoney = 5000;   // 成功條件：達到這個金額就成功

    [Header("瘋狂灑幣 (最後幾秒)")]
    public float feverTime = 10f;      // 剩下幾秒時開始瘋狂灑幣
    public Text feverText;             // "FEVER TIME!" 文字
    public float feverBgmPitch = 1.2f; // 瘋狂時背景音樂加快

    [Header("音效 / 音樂")]
    public AudioClip bgm;           // 背景音樂 (循環播放)
    [Range(0, 1)] public float bgmVolume = 0.45f;
    public AudioClip countSE;       // 倒數 3、2、1
    public AudioClip goSE;          // GO!
    public AudioClip feverSE;       // 瘋狂灑幣開始的音效
    public AudioClip winSE;
    public AudioClip loseSE;

    public bool IsGameOver { get; private set; }
    public bool IsPlaying => this.started && !IsGameOver; // 倒數完、還沒結束 → 小雞才能動

    int money = 0;
    float time;
    float moneyPunch;
    bool fever;
    bool started;
    float countdown;
    int lastCount;
    float goTimer;
    int gainSum;          // 短時間內連續得分會加總顯示
    float gainTimer;
    float flashAlpha;
    float shakeTimer;
    Vector3 camBasePos;
    Camera cam;
    LevelData level;       // 這次玩的關卡
    CoinFactory factory;
    PlayerController player;
    AudioSource aud;       // 音效用
    AudioSource bgmSource; // 背景音樂用

    const float GainShowTime = 0.9f;

    void Start()
    {
        this.factory = FindAnyObjectByType<CoinFactory>();
        this.player = FindAnyObjectByType<PlayerController>();
        this.cam = Camera.main;
        if (this.cam != null) this.camBasePos = this.cam.transform.position;

        // 讀取選單選的關卡；沒有的話 (直接 Play 這個場景) 用預設關卡
        this.level = LevelManager.Current != null ? LevelManager.Current : this.defaultLevel;
        if (this.level != null)
        {
            this.timeLimit = this.level.timeLimit;
            this.targetMoney = this.level.targetMoney;
            this.feverTime = this.level.feverTime;
            if (this.factory != null) this.factory.ApplyLevel(this.level);
        }
        this.time = this.timeLimit;
        this.aud = GetComponent<AudioSource>();
        if (this.resultPanel != null) this.resultPanel.SetActive(false);
        if (this.feverText != null) this.feverText.gameObject.SetActive(false);
        if (this.gainText != null) this.gainText.gameObject.SetActive(false);
        if (this.flashImage != null) this.flashImage.color = new Color(1f, 0.85f, 0.3f, 0);

        // 開場：先顯示操作說明 + 倒數，倒數完才開始
        if (this.factory != null) this.factory.enabled = false;
        if (this.startPanel != null) this.startPanel.SetActive(true);
        if (this.startInfoText != null)
            this.startInfoText.text = "Goal  $" + this.targetMoney + "  in  " + this.timeLimit + " s";
        this.countdown = this.countdownTime;
        this.lastCount = -1;

        // 背景音樂：另外加一個 AudioSource 專門播音樂，設定循環
        this.bgmSource = gameObject.AddComponent<AudioSource>();
        this.bgmSource.clip = this.bgm;
        this.bgmSource.loop = true;
        this.bgmSource.volume = this.bgmVolume;
        this.bgmSource.playOnAwake = false;
        if (this.bgm != null) this.bgmSource.Play();

        UpdateUI();
    }

    // ---------- 開場倒數 ----------
    void UpdateCountdown()
    {
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            this.countdown = 0; // Space / Enter 跳過倒數

        this.countdown -= Time.deltaTime;
        int n = Mathf.CeilToInt(this.countdown);
        if (n != this.lastCount && n > 0)
        {
            this.lastCount = n;
            if (this.countdownText != null) this.countdownText.text = n.ToString();
            if (this.countSE != null) this.aud.PlayOneShot(this.countSE);
        }
        // 每秒數字彈一下
        if (this.countdownText != null)
        {
            float f = this.countdown - Mathf.Floor(this.countdown);
            this.countdownText.transform.localScale = Vector3.one * (1f + f * 0.5f);
        }

        if (this.countdown <= 0) BeginGame();
    }

    void BeginGame()
    {
        this.started = true;
        if (this.factory != null) this.factory.enabled = true;
        if (this.goSE != null) this.aud.PlayOneShot(this.goSE);
        // 說明框關掉，只留 "GO!" 0.6 秒
        if (this.startPanel != null && this.countdownText != null)
        {
            foreach (Transform child in this.startPanel.transform)
                child.gameObject.SetActive(child == this.countdownText.transform);
            this.startPanel.GetComponent<Image>().enabled = false;
        }
        if (this.countdownText != null) this.countdownText.text = "GO!";
        this.goTimer = 0.6f;
    }

    // 最後 feverTime 秒：瘋狂灑幣
    void StartFever()
    {
        this.fever = true;
        if (this.factory != null) this.factory.StartFever();
        if (this.feverSE != null) this.aud.PlayOneShot(this.feverSE);
        this.bgmSource.pitch = this.feverBgmPitch;
        if (this.feverText != null) this.feverText.gameObject.SetActive(true);
    }

    // FEVER 文字：放大縮小 + 彩虹變色
    void AnimateFeverText()
    {
        if (this.feverText == null) return;
        float s = 1 + Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.15f;
        this.feverText.transform.localScale = Vector3.one * s;
        this.feverText.color = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.8f, 1f), 0.75f, 1f);
    }

    // 角色接住錢幣時呼叫
    public void AddMoney(int value)
    {
        if (IsGameOver) return;
        this.money += value;
        this.moneyPunch = 1;

        // 金錢旁邊跳出 "+金額" (連續接到會加總)
        this.gainSum = this.gainTimer > 0 ? this.gainSum + value : value;
        this.gainTimer = GainShowTime;
        if (this.gainText != null)
        {
            this.gainText.gameObject.SetActive(true);
            this.gainText.text = "+" + this.gainSum;
        }

        // 金幣：全畫面金光 + 攝影機晃動
        if (value >= 1000)
        {
            this.flashAlpha = 0.45f;
            this.shakeTimer = 0.25f;
        }

        if (this.money >= this.targetMoney)
        {
            EndGame(true); // 達到目標 → 成功
        }
        UpdateUI();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) BackToMenu(); // Esc 回選單

        UpdateEffects();

        if (IsGameOver)
        {
            if (kb != null && kb.rKey.wasPressedThisFrame) Restart();
            if (kb != null && kb.mKey.wasPressedThisFrame) BackToMenu();
            return;
        }

        if (!this.started)
        {
            UpdateCountdown();
            return;
        }

        // GO! 顯示一下就消失
        if (this.goTimer > 0)
        {
            this.goTimer -= Time.deltaTime;
            if (this.countdownText != null)
                this.countdownText.transform.localScale = Vector3.one * (1f + (0.6f - this.goTimer));
            if (this.goTimer <= 0 && this.startPanel != null) this.startPanel.SetActive(false);
        }

        this.time -= Time.deltaTime;
        if (this.time <= 0)
        {
            this.time = 0;
            EndGame(this.money >= this.targetMoney); // 時間到還沒達到 → 失敗
        }
        if (IsGameOver)
        {
            UpdateUI();
            return;
        }

        if (!this.fever && this.time <= this.feverTime) StartFever();
        if (this.fever) AnimateFeverText();
        UpdateUI();
    }

    // 得分特效的動畫 (每一幀)
    void UpdateEffects()
    {
        // 1. 金錢數字放大彈一下 + 變白再變回金色
        if (this.moneyText != null)
        {
            this.moneyPunch = Mathf.MoveTowards(this.moneyPunch, 0, Time.deltaTime * 3f);
            this.moneyText.transform.localScale = Vector3.one * (1 + 0.5f * this.moneyPunch);
            this.moneyText.color = Color.Lerp(new Color(1f, 0.88f, 0.3f), Color.white, this.moneyPunch);
        }

        // 2. "+金額" 往上飄、淡出
        if (this.gainText != null && this.gainTimer > 0)
        {
            this.gainTimer -= Time.deltaTime;
            float t = 1 - this.gainTimer / GainShowTime;        // 0 → 1
            var rt = this.gainText.rectTransform;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -10 + t * 40);
            this.gainText.transform.localScale = Vector3.one * (t < 0.15f ? Mathf.Lerp(0.5f, 1.3f, t / 0.15f) : 1.3f - (t - 0.15f) * 0.35f);
            Color c = this.gainText.color;
            c.a = Mathf.Clamp01(this.gainTimer / (GainShowTime * 0.4f));
            this.gainText.color = c;
            if (this.gainTimer <= 0) this.gainText.gameObject.SetActive(false);
        }

        // 3. 全畫面金光淡出
        if (this.flashImage != null)
        {
            this.flashAlpha = Mathf.MoveTowards(this.flashAlpha, 0, Time.deltaTime * 1.5f);
            Color c = this.flashImage.color;
            c.a = this.flashAlpha;
            this.flashImage.color = c;
        }

        // 4. 攝影機晃動
        if (this.cam != null)
        {
            if (this.shakeTimer > 0)
            {
                this.shakeTimer -= Time.deltaTime;
                this.cam.transform.position = this.camBasePos + Random.insideUnitSphere * this.shakePower * (this.shakeTimer / 0.25f);
            }
            else
            {
                this.cam.transform.position = this.camBasePos;
            }
        }
    }

    void EndGame(bool success)
    {
        if (IsGameOver) return;
        IsGameOver = true;

        // 停止產生錢幣並清除畫面上的錢幣
        if (this.factory != null) this.factory.enabled = false;
        foreach (CoinController c in FindObjectsByType<CoinController>())
        {
            Destroy(c.gameObject);
        }

        // 存最高分 / 過關紀錄
        int oldBest = this.level != null ? LevelManager.GetBest(this.level) : 0;
        LevelManager.SaveResult(this.level, this.money, success);
        bool newRecord = this.level != null && this.money > oldBest;

        if (this.player != null) this.player.ShowResult(success);
        this.bgmSource.Stop();
        if (this.feverText != null) this.feverText.gameObject.SetActive(false);
        if (this.startPanel != null) this.startPanel.SetActive(false);
        this.aud.PlayOneShot(success ? this.winSE : this.loseSE);

        if (this.resultPanel != null)
        {
            this.resultPanel.SetActive(true);
            this.resultText.text = success ? "SUCCESS!" : "FAILED...";
            this.resultText.color = success ? new Color(1f, 0.78f, 0.1f) : new Color(0.55f, 0.6f, 0.75f);
            this.resultDetail.text = "Money  $" + this.money + "  /  Goal  $" + this.targetMoney +
                                     (newRecord ? "   NEW RECORD!" : "") +
                                     "\nR = Restart     M = Menu";
        }
    }

    // 重新開始 (Restart 按鈕也會呼叫)
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 回選單 (Menu 按鈕、M 鍵、Esc 鍵會呼叫)
    public void BackToMenu()
    {
        LevelManager.BackToMenu();
    }

    void UpdateUI()
    {
        if (this.moneyText != null) this.moneyText.text = "$ " + this.money;
        if (this.timerText != null)
        {
            this.timerText.text = "Time  " + this.time.ToString("F1");
            this.timerText.color = this.time <= this.feverTime ? new Color(1f, 0.35f, 0.3f) : Color.white;
        }
        if (this.goalText != null)
        {
            string lvName = this.level != null ? this.level.levelName + "   " : "";
            this.goalText.text = lvName + "Goal  $" + this.targetMoney;
        }
        if (this.goalFill != null) this.goalFill.fillAmount = Mathf.Clamp01((float)this.money / this.targetMoney);
    }
}

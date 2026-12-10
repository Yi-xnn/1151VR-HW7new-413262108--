# 1151VR-HW7new-413262108--
# 作業七：小雞接錢幣 Chick Coin Catch（3D）

## 操作方式

| 畫面 | 按鍵 | 動作 |
|---|---|---|
| 選單 | 滑鼠點關卡 / `1` `2` `3` | 開始關卡 |
| 選單 | `Delete` | 清除所有最高分紀錄 |
| 開場倒數 | `Space` / `Enter` | 跳過倒數 |
| 遊戲 | `W` `A` `S` `D` / 方向鍵 | 前後左右移動 |
| 遊戲 | `Esc` | 回選單 |
| 結束後 | `R` / 點 **Restart** | 重玩這一關 |
| 結束後 | `M` / 點 **Menu** | 回選單 |

> 遊戲一開始也會在畫面中間顯示操作說明（HOW TO PLAY），倒數 3、2、1、GO! 才開始。

| 選單 | 開場說明 + 倒數 | 遊戲中 |
|---|---|---|
| ![選單](screenshots/menu.png) | ![開場](screenshots/start.png) | ![遊戲](screenshots/game.png) |

| 得分特效（接到金幣） | 結果 |
|---|---|
| ![得分](screenshots/score.png) | ![結果](screenshots/result.png) |

---

## ⭐ 所有特色總整理

| 分類 | 特色 | 說明 |
|---|---|---|
| **3D** | 3D 場地 | 有木頭圍欄的草地場地，攝影機從斜上方 22° 俯視 |
| | 3D 移動 | 小雞用 WASD 前後左右跑，斜走不會變快，碰到邊界會停 |
| | 3D 掉落 | 錢幣在場地上空隨機 X（左右）+ Z（前後）位置掉下來 |
| | 3D 碰撞 | 課本 `d < r1 + r2` 升級成 3D 球體距離 |
| | 落點標記 | 錢幣正下方地上有黑色半透明圓圈，越接近地面越大 |
| **角色** | 可愛小雞 | 圓身體、白肚子、大眼睛 + 反光、腮紅、翅膀、呆毛、橘嘴橘腳 |
| | 平滑移動 | 有加速、減速，不會一按就全速 |
| | 轉身 | 跑的時候面向移動方向，停下來轉回來看鏡頭 |
| | 動畫 | 走路彈跳、跑步前傾、接到跳一下、成功一直跳、失敗垂頭喪氣 |
| **錢幣** | 三種錢幣 | 金 1000、銀 100、銅 10，大小和顏色不同 |
| | 雙層造型 | 外圈 + 正面兩層，有自發光 |
| | 旋轉掉落 | 一邊轉一邊掉 |
| | 自動消失 | 掉到地面縮小 0.25 秒後刪除；掉出畫面也刪除 |
| | 越來越快 | 掉落速度隨時間增加（有上限） |
| **得分特效** | 3D 飄字 | 接到的地方彈出 `+100`、`+1000!`，先放大再縮回、往上飄、淡出，有黑色陰影 |
| | 粒子爆發 | 噴出跟錢幣同色的閃亮粒子，金幣粒子最多最大 |
| | 依價值加強 | 金幣 1.8 倍、銀幣 1.3 倍、銅幣 1 倍（字、粒子大小、粒子數量） |
| | 金錢跳動 | 左上角金錢放大 1.5 倍、閃白光再變回金色 |
| | 加分提示 | 金錢旁邊跳出 `+1000` 往上飄，連續接到會加總 |
| | 金幣全畫面金光 | 接到金幣整個畫面閃一下金光 |
| | 金幣畫面震動 | 接到金幣攝影機晃一下 |
| | 金幣專屬音效 | 金幣是比較華麗的音效 |
| **開場** | 操作說明 | 開始前畫面中間顯示 HOW TO PLAY：移動方式、錢幣價值、這一關的目標、Esc / Space |
| | 倒數 | 3、2、1、GO!，每個數字有音效、會彈跳；倒數時小雞不能動、錢幣不會掉 |
| | 可跳過 | Space / Enter 直接開始 |
| **規則** | 成功 / 失敗 | 達到目標立刻 SUCCESS!；時間到沒達到 FAILED... |
| | FEVER TIME | 最後 10 秒狂灑錢幣、金幣變多、文字彩虹閃爍、音樂加速 |
| | 3 個關卡 | EASY / NORMAL / HARD，時間、目標、速度、機率都不同 |
| **UI** | 頂部資訊列 | 金錢、關卡名 + 目標 + 進度條、倒數時間 |
| | 進度條 | Image Filled，金額越多越長 |
| | 時間變紅 | FEVER 時時間文字變紅 |
| | 結果畫面 | 放在上半部不擋小雞；Restart / Menu 按鈕；破紀錄顯示 NEW RECORD! |
| **選單** | 簡單選單 | 標題 + 提示 + 三個關卡按鈕（名稱、目標 / 時間、最高分） |
| | 過關標記 | 過關的關卡名字變成 `* EASY *` |
| | 待機小雞 | 選單背景小雞在場地中間彈跳 |
| **存檔** | 最高分 | PlayerPrefs，每關分開記，關掉遊戲也還在 |
| **聲音** | 背景音樂 | 自製循環音樂；選單 0.9 倍速、FEVER 1.2 倍速 |
| | 音效 | 倒數、GO!、接銀銅幣、接金幣、FEVER、成功、失敗 |
| **畫面** | 背景 | 漸層天空、發光太陽、會飄的雲、山丘、樹、花 |
| | 光影 | 柔和陰影、三色環境光 |
| | 後製 | Bloom、Vignette、Tonemapping |
| **程式設計** | 關卡資料 | ScriptableObject，改難度 / 新增關卡不用改程式 |
| | 場景切換 | static 變數把選的關卡帶到遊戲場景 |
| | 效能 | 錢幣共用 static 參考；掉落物、特效、飄字都會自動刪除 |
| | 不用 physics | 全部用程式移動 + 距離判斷，沒有 Rigidbody / Collider |

---

## 目錄

- [操作方式](#-操作方式)
- [所有特色總整理](#-所有特色總整理)

1. [遊戲簡介](#1-遊戲簡介)
2. [作業要求對照表](#2-作業要求對照表)
3. [怎麼打開、怎麼玩](#3-怎麼打開怎麼玩)
4. [關卡](#4-關卡)
5. [每個東西的詳細說明（做什麼 / 特點 / 怎麼做的）](#5-每個東西的詳細說明)
6. [遊戲流程圖](#6-遊戲流程圖)
7. [專案資料夾結構](#7-專案資料夾結構)
8. [想調整什麼，改哪裡](#8-想調整什麼改哪裡)
9. [上傳到 GitHub](#9-上傳到-github)
10. [常見問題](#10-常見問題)
11. [Demo / 報告重點](#11-demo--報告重點)

---

## 1. 遊戲簡介

一隻**黃色小雞**在有圍欄的 **3D 草地場地**上，用 WASD **前後左右**跑來跑去，接住從天上掉下來的**金幣 (1000)、銀幣 (100)、銅幣 (10)**。

- 先在**選單**選關卡：EASY / NORMAL / HARD
- 時間內存到**目標金額** → **SUCCESS!**；時間到還沒存到 → **FAILED...**
- 錢幣會在**地上顯示落點**（黑色圓圈），越接近地面圓圈越大
- 最後 **10 秒是 FEVER TIME**：錢幣狂灑、金幣變多、音樂加速
- 每關都會記錄**最高分**，過關的關卡名字會加上 `* *`

---

## 2. 作業要求對照表

| 老師要求 | 完成方式 | 詳細說明 |
|---|---|---|
| 開啟一個 3D 專案、建立一個 3D 角色 | Unity 6 URP 3D 專案；小雞是 3D 模型，可以在 3D 空間前後左右移動 | [5-4](#5-4-小雞角色) |
| 建立掉落物：金幣 1000、銀幣 100、銅幣 10 | 三個錢幣 Prefab | [5-5](#5-5-錢幣-prefab) |
| 從上方往下掉落（畫面由左至右隨機掉落） | Factory 在場地上空隨機 X（左右）+ 隨機 Z（前後）產生 | [5-9](#5-9-產生器-factory) |
| 掉出畫面自動 Destroy | 掉到地面（`fallDistance`）縮小後 Destroy；掉出攝影機畫面也 Destroy | [5-6](#5-6-錢幣掉落與消失) |
| 被角色接住觸發事件 | 3D 距離 `d < r1 + r2` → 通知角色 → 角色通知導演 | [5-8](#5-8-碰撞偵測) |
| 建立 Prefab 與產生器 (Factory) | 錢幣 Prefab + `CoinFactory` | [5-5](#5-5-錢幣-prefab)、[5-9](#5-9-產生器-factory) |
| Factory：每隔一定時間、隨機位置、參數可調 (Interval / Speed / Rate) | `interval`、`speed`、`goldRate`、`silverRate`，可在關卡資料調整 | [5-9](#5-9-產生器-factory)、[5-17](#5-17-關卡資料-scriptableobject) |
| UI：所持金錢 Money、倒數時間 Timer | 左上金錢、右上時間、中上目標進度條 | [5-11](#5-11-遊戲-ui金錢時間目標進度條) |
| 導演：更新 UI、接收角色通知更新分數、時間結束停止遊戲 | `GameDirector` | [5-10](#5-10-導演-director) |

**額外做的：** 3D 場地與俯視攝影機、落點標記、選單選關、3 個關卡、最高分存檔、成功 / 失敗條件、FEVER TIME、背景音樂、音效、粒子特效、飄字、小雞動畫、難度漸增、後製效果。

---

## 3. 怎麼打開、怎麼玩

### 打開

1. **Unity Hub** → 清單沒有 CH8 的話：**Add → Add project from disk** → 選 `桌面\Unity\CH8`
2. 開啟後，Project 視窗 → `Assets/Scenes` → 雙擊 **MenuScene**
3. 按 **▶ Play**，**先用滑鼠點一下 Game 視窗**，鍵盤才有反應

> 直接開 **GameScene** 按 Play 也可以，會用預設關卡 NORMAL，方便測試。

### 操作

見最上面的 [操作方式](#-操作方式)。遊戲開始時畫面中間也會顯示。

### 規則

- 開始前先顯示操作說明，倒數 3、2、1、GO! 才開始
- 金幣 1000、銀幣 100、銅幣 10
- 存到目標 → 立刻 **SUCCESS!**（小雞一直開心地跳）
- 時間到沒存到 → **FAILED...**（小雞垂頭喪氣）
- 錢幣越掉越快
- 最後 10 秒 **FEVER TIME**
- 破紀錄會顯示 **NEW RECORD!**

---

## 4. 關卡

| | **EASY** | **NORMAL** | **HARD** |
|---|---|---|---|
| 按鈕顏色 | 綠 | 橘 | 紅 |
| 時間 | 60 秒 | 60 秒 | **45 秒** |
| 目標 | $3000 | $5000 | **$6000** |
| 產生間隔 Interval | 1.0 秒 | 0.8 秒 | 0.6 秒 |
| 初始速度 Speed | 2.5 | 3.0 | 4.0 |
| 金幣 / 銀幣機率 Rate | 10% / 30% | 10% / 30% | 8% / 27% |
| 每秒加速 / 最高速度 | 0.02 / 4.5 | 0.03 / 6 | 0.06 / 8 |
| FEVER 間隔 / 每次幾枚 | 0.2 秒 / 2 | 0.15 秒 / 2 | 0.12 秒 / 3 |
| FEVER 金幣 / 銀幣機率 | 25% / 40% | 25% / 40% | 20% / 35% |

---

## 5. 每個東西的詳細說明

每一項都分成：**做什麼**、**特點**、**怎麼做的**。

---

### 5-1. 3D 場景與攝影機

| 位置 | GameScene / MenuScene → **Main Camera** |
|---|---|

**做什麼**
從斜上方俯瞰整個場地，讓玩家看得到小雞的前後左右位置。

**特點**
- 斜 22° 往下看，有深度感，看得出哪個錢幣在前面、哪個在後面
- 場地在畫面下半部，錢幣從畫面上方掉進來
- 開啟後製效果（光暈、暗角、色調）

**怎麼做的**
| 設定 | 數值 |
|---|---|
| Position | (0, 8, -10.5)：高 8、往後退 10.5 |
| Rotation | (22, 0, 0)：往下看 22° |
| Field of View | 55 |
| Rendering → Post Processing | 打勾 |

---

### 5-2. 遊戲場地（草地 + 圍欄）

| 位置 | **Ground → PlayField**（FieldGrass、Fence） |
|---|---|

**做什麼**
標出小雞可以跑、錢幣會掉的範圍。

**特點**
- 淺綠色草地 = 遊戲範圍，外面是深一點的草地
- 左、右、後三邊有木頭圍欄；前面（靠攝影機那邊）不放，才不會擋到小雞
- 場地範圍：X 從 -7.8 到 7.8、Z 從 -3.1 到 7.1

**怎麼做的**
- **FieldGrass**：一個壓扁的 Cube（15.6 × 0.02 × 10.2），淺綠材質 `PlayField`
- **Fence**：每 1.6 公尺一根柱子（小 Cube 0.18 × 0.7 × 0.18），兩條橫桿（細長 Cube），材質用 `TreeTrunk`（木頭色）
- 小雞和錢幣的範圍比圍欄小一點（X ±7、Z -2.5 ~ 6.5），看起來不會穿過圍欄

---

### 5-3. 背景（天空、太陽、雲、山、樹、花）

| 位置 | **Background**（Sky、Sun、Hill、Clouds）、**Ground**（Grass、Trees、Flowers） |
|---|---|

**做什麼**
裝飾畫面，讓遊戲看起來像在一個可愛的草原上。

**特點**
- 天空是**漸層**（上面藍、下面偏暖白）
- 雲會**慢慢飄**，飄出畫面會從另一邊回來
- 太陽在後製 Bloom 下會**發光**
- 樹和花都是用基本形狀組成，**沒有外部模型**
- 花只種在場地**外面**，不會跟錢幣搞混

**怎麼做的**
| 東西 | 做法 |
|---|---|
| 天空 Sky | 一個超大的 Quad 放在最後面 (z = 75)，貼上 `Textures/SkyGradient.png`，材質用 **Unlit**（不受光影響） |
| 太陽 Sun | Sphere，Unlit 材質，顏色值大於 1（HDR），Bloom 會讓它發光 |
| 山 Hill | 壓扁的大 Sphere，一半埋在地下，遠的淺綠、近的深綠 |
| 雲 Clouds | 5 顆白色 Sphere 擠在一起成一朵，掛 `CloudMover.cs` |
| 樹 Trees | Cylinder 樹幹 + 兩顆 Sphere 樹葉 |
| 花 Flowers | 小 Sphere（粉、白、黃），隨機撒在場地外 |

**`CloudMover.cs`**：
```csharp
transform.Translate(speed * Time.deltaTime, 0, 0, Space.World);  // 往右飄
if (transform.position.x > maxX) p.x = minX;                     // 超過右邊 → 回到左邊
```

---

### 5-4. 小雞角色

| 位置 | `Prefabs/Player.prefab`、`Scripts/PlayerController.cs` |
|---|---|

**做什麼**
玩家操控的 3D 角色，在場地上前後左右跑，接住錢幣。

**特點**
- **可愛造型**：圓滾滾身體、白肚子、大眼睛 + 反光、粉紅腮紅、小翅膀、橘色嘴和腳、頭上呆毛
- **3D 移動**：WASD 前後左右，斜著走也不會比較快
- **平滑加減速**：不是一按就全速，比較有手感
- **會轉身**：跑的時候面向移動方向，停下來會轉回來看鏡頭
- **動畫**：走路彈跳、跑步前傾、接到錢幣跳一下、成功一直跳、失敗垂頭喪氣
- 跑不出場地（碰到邊界會停住）

**怎麼做的**

*外觀：* 全部用 Sphere 組成，放在子物件 `Model` 底下（放大 1.3 倍）。所有零件都**刪除 Collider**（不使用 physics）。

```
Player（PlayerController + AudioSource）
└─ Model（動畫只動這個）
   ├─ Body、Belly、Tuft1、Tuft2
   ├─ EyeL/R、EyeShineL/R、CheekL/R
   ├─ WingL/R、FootL/R
   └─ Beak
```

*移動：*
```csharp
Vector3 input = Vector3.zero;
if (A 或 ←) input.x -= 1;   if (D 或 →) input.x += 1;
if (W 或 ↑) input.z += 1;   if (S 或 ↓) input.z -= 1;
if (input.sqrMagnitude > 1) input.Normalize();   // 斜走不會變快

// 慢慢加速到目標速度
velocity = Vector3.MoveTowards(velocity, input * moveSpeed, acceleration * Time.deltaTime);
Vector3 p = transform.position + velocity * Time.deltaTime;
p.x = Mathf.Clamp(p.x, -limitX, limitX);   // 限制在場地內
p.z = Mathf.Clamp(p.z, minZ, maxZ);
```

*轉身：* 模型正面朝 -Z，所以用 `atan2(-x, -z)` 算角度，再用 `LerpAngle` 慢慢轉過去。
```csharp
targetYaw = Mathf.Atan2(-velocity.x, -velocity.z) * Mathf.Rad2Deg;
yaw = Mathf.LerpAngle(yaw, targetYaw, turnSpeed * Time.deltaTime);
model.localRotation = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(-speed01 * 12f, 0, 0); // 轉向 + 前傾
```

*彈跳：* 用 `Mathf.Sin` 做上下擺動，跑越快跳越大；接到錢幣時 `hopTimer` 讓它跳一下。
```csharp
float bob = Mathf.Abs(Mathf.Sin(bobTime)) * Mathf.Lerp(0.04f, 0.15f, speed01);
float hop = Mathf.Sin(hopTimer / HopDuration * Mathf.PI) * 0.35f;
model.localPosition = modelPos + Vector3.up * (bob + hop);
```

| 參數 | 預設 | 意思 |
|---|---|---|
| `moveSpeed` | 8 | 最高速度 |
| `acceleration` | 45 | 加速度 |
| `turnSpeed` | 12 | 轉身速度 |
| `limitX` / `minZ` / `maxZ` | 7 / -2.5 / 6.5 | 場地範圍 |
| `catchRadius` | 1.0 | 碰撞半徑 r2 |
| `catchOffset` | (0, 1.15, 0) | 碰撞中心（身體中間） |

---

### 5-5. 錢幣 Prefab

| 位置 | `Prefabs/GoldCoin`、`SilverCoin`、`CopperCoin` |
|---|---|

**做什麼**
三種掉落物，每種價值不同。

**特點**
| | 金幣 | 銀幣 | 銅幣 |
|---|---|---|---|
| 價值 `value` | 1000 | 100 | 10 |
| 大小 | 1.0 | 0.85 | 0.75 |
| 碰撞半徑 `radius` | 0.5 | 0.425 | 0.375 |
| 特效顏色 | 金 | 淡藍白 | 橘 |

- 有**外圈 + 正面**兩層，看起來像真的硬幣
- 材質有一點**自發光**，在陰影裡也很亮
- 掉落時會**旋轉**

**怎麼做的**
- 根物件旋轉 (90, 0, 0)，讓圓面立起來
- 子物件 `Body`：Cylinder（外圈，深色材質 `GoldDark`）
- 子物件 `Face`：比較小、比較厚的 Cylinder（正面，亮色材質 `Gold`）
- 根物件掛 `CoinController`，設定 `value`、`radius`、`effectColor`、`markerPrefab`
- **三個 Prefab 只差在材質、大小、數值**，程式完全一樣

---

### 5-6. 錢幣掉落與消失

| 位置 | `Scripts/CoinController.cs` |
|---|---|

**做什麼**
讓錢幣往下掉，掉到地面就消失。

**特點**
- **不使用 physics**（沒有 Rigidbody），自己用程式移動
- 速度乘 `Time.deltaTime`，不管電腦快慢速度都一樣
- 掉到地面不是突然不見，而是**縮小 0.25 秒**才消失
- 雙重保險：掉出攝影機畫面也會 Destroy

**怎麼做的**
```csharp
// 往下掉 + 旋轉
transform.Translate(0, -dropSpeed * Time.deltaTime, 0, Space.World);
transform.Rotate(0, spinSpeed * Time.deltaTime, 0, Space.World);

// 掉落距離 = 出生高度 - 現在高度，超過 fallDistance (11.7) 就開始縮小
if (startY - transform.position.y >= fallDistance) vanishing = true;

// 縮小動畫
transform.localScale = Vector3.Lerp(baseScale, Vector3.zero, vanishTime / 0.25f);
if (vanishTime >= 0.25f) Destroy(gameObject);

// 保險：掉出畫面
if (cam.WorldToViewportPoint(transform.position).y < -0.1f) Destroy(gameObject);
```

> **為什麼要 Destroy？** 如果不刪掉，掉下去的錢幣會越來越多，遊戲會越來越卡。

---

### 5-7. 落點標記

| 位置 | `Prefabs/CoinMarker.prefab`、`CoinController.cs` 的 `UpdateMarker()` |
|---|---|

**做什麼**
在錢幣正下方的地上顯示一個**半透明黑色圓圈**，告訴玩家錢幣會掉在哪裡。

**特點**
- 3D 遊戲從斜上方看，**很難判斷錢幣在前面還是後面**，有標記就知道要跑去哪
- 錢幣越接近地面，圓圈**越大**（從 0.3 倍長到 1.2 倍）
- 錢幣消失，標記也一起消失

**怎麼做的**
- Prefab：壓扁的 Cylinder，材質 `CoinMarker`（**Unlit + Transparent**，黑色、透明度 35%），不產生陰影
- 錢幣 `Start()` 時在正下方 (x, 0.03, z) 產生標記
- 每一幀依錢幣高度調整大小：
```csharp
float t = Mathf.Clamp01(1 - transform.position.y / startY);  // 0 = 剛出生，1 = 到地面
float size = radius * 2f * Mathf.Lerp(0.3f, 1.2f, t);
marker.localScale = new Vector3(size, 0.01f, size);
```
- 錢幣被 Destroy 時，Unity 會呼叫 `OnDestroy()`，在裡面把標記也刪掉：
```csharp
void OnDestroy() { if (marker != null) Destroy(marker.gameObject); }
```

---

### 5-8. 碰撞偵測

| 位置 | `CoinController.cs` |
|---|---|

**做什麼**
判斷小雞有沒有接到錢幣。

**特點**
- 用課本 **8-6 的方法：d < r1 + r2**
- 改成 **3D 版本**：把錢幣和小雞都當成**球**，算兩個球心的 3D 距離
- 不使用 Collider / Rigidbody

**怎麼做的**
```
  錢幣（球心 p1，半徑 r1）
       ●
        \   d = 兩個球心的距離
         \
          ◯   小雞（球心 p2，半徑 r2）
```
- d > r1 + r2 → 沒碰到
- d < r1 + r2 → **接住！**

```csharp
float d = (transform.position - player.CatchCenter).magnitude;  // 3D 距離
if (d < radius + player.catchRadius)
{
    player.CatchCoin(this);   // 觸發事件：通知角色
    Destroy(gameObject);
}
```
- `CatchCenter` = 小雞位置 + (0, 1.15, 0)，也就是身體中間
- **優化**：`player` 和 `cam` 用 `static` 存起來，所有錢幣共用，不用每枚都 `Find`

---

### 5-9. 產生器 Factory

| 位置 | GameScene → **CoinFactory**、`Scripts/CoinFactory.cs` |
|---|---|

**做什麼**
每隔一段時間，在場地上空隨機位置產生錢幣。

**特點**
- **Interval**：產生間隔
- **Speed**：掉落速度，而且會**越來越快**（有上限）
- **Rate**：金幣、銀幣、銅幣的機率
- 位置：X（左右）和 Z（前後）都隨機
- FEVER TIME 時切換成「瘋狂模式」的參數
- 參數由**關卡資料**決定

**怎麼做的**

*計時產生：*
```csharp
float nowInterval = IsFever ? feverInterval : interval;
delta += Time.deltaTime;             // 累加經過的時間
if (delta >= nowInterval)            // 超過間隔
{
    delta = 0;
    int count = IsFever ? feverCoinsPerSpawn : 1;
    for (int i = 0; i < count; i++) Spawn();
}
```

*依機率選錢幣：* `Random.value` 是 0~1 的亂數，切成三段。
```csharp
float dice = Random.value;
if (dice < goldRate) prefab = goldPrefab;                      // 0.0 ~ 0.1  金
else if (dice < goldRate + silverRate) prefab = silverPrefab;  // 0.1 ~ 0.4  銀
else prefab = copperPrefab;                                    // 0.4 ~ 1.0  銅
```

*隨機位置 + Instantiate：*
```csharp
float x = Random.Range(minX, maxX);   // 左右 -7 ~ 7
float z = Random.Range(minZ, maxZ);   // 前後 -2.5 ~ 6.5
GameObject coin = Instantiate(prefab, new Vector3(x, spawnY, z), prefab.transform.rotation);
coin.GetComponent<CoinController>().dropSpeed = currentSpeed;
```

*越來越快：*
```csharp
currentSpeed = Mathf.Min(maxSpeed, currentSpeed + speedUpPerSecond * Time.deltaTime);
```

| 方法 | 誰呼叫 | 做什麼 |
|---|---|---|
| `ApplyLevel(level)` | 導演 | 套用關卡參數 |
| `StartFever()` | 導演 | 進入瘋狂模式 |
| `SetParameter(...)` | 任何程式 | 一次設定 interval / speed / rate |

---

### 5-10. 導演 Director

| 位置 | GameScene → **GameDirector**、`Scripts/GameDirector.cs` |
|---|---|

**做什麼**
管理整場遊戲：讀關卡、倒數、加分、判斷輸贏、更新 UI、結束遊戲。

**特點**
- **接收角色通知加分**（錢幣 → 角色 → 導演）
- 達到目標**立刻成功**；時間到沒達到就失敗
- 剩 10 秒自動開啟 FEVER TIME
- 結束時**停止 Factory、清除所有錢幣**、停止音樂
- 自動存最高分

**怎麼做的**

*讀關卡（Start）：*
```csharp
level = LevelManager.Current != null ? LevelManager.Current : defaultLevel;
timeLimit = level.timeLimit;
targetMoney = level.targetMoney;
feverTime = level.feverTime;
factory.ApplyLevel(level);
```

*加分（角色呼叫）：*
```csharp
public void AddMoney(int value)
{
    money += value;
    if (money >= targetMoney) EndGame(true);   // 達到目標 → 成功
}
```

*每一幀（Update）：*
```csharp
time -= Time.deltaTime;
if (time <= 0) EndGame(money >= targetMoney);    // 時間到
if (!fever && time <= feverTime) StartFever();   // 剩 10 秒
UpdateUI();
```

*結束（EndGame）：*
```csharp
factory.enabled = false;                                  // 停止產生
foreach (var c in FindObjectsByType<CoinController>())    // 清除錢幣
    Destroy(c.gameObject);
LevelManager.SaveResult(level, money, success);           // 存紀錄
player.ShowResult(success);                               // 小雞反應
bgmSource.Stop();                                         // 停音樂
aud.PlayOneShot(success ? winSE : loseSE);                // 成功 / 失敗音效
resultPanel.SetActive(true);                              // 顯示結果
```

---

### 5-11. 遊戲 UI：金錢、時間、目標進度條

| 位置 | GameScene → **Canvas**（MoneyPanel、TimerPanel、GoalPanel） |
|---|---|

**做什麼**
顯示目前金錢、剩餘時間、關卡與目標進度。

**特點**
- 圓角半透明面板，背景看得到
- 加分時金錢數字會**放大 + 閃白光**，旁邊跳出 `+金額`（見 [5-21](#5-21-得分特效)）
- 操作說明**不放在下面**，改在開場顯示（見 [5-22](#5-22-開場操作說明--倒數)）
- 進入 FEVER（最後 10 秒）時間會**變紅**
- 目標進度條會隨金錢變長，滿了就過關
- 畫面大小改變時 UI 會自動縮放

**怎麼做的**

| UI | 做法 |
|---|---|
| 面板 | Image，Source Image 用內建圓角圖 `UISprite`，Image Type = **Sliced**，半透明深藍 |
| 文字 | Legacy **Text** + **Outline**（黑色外框比較清楚） |
| 金幣圖示 | Image，用內建圓形圖 `Knob`，金色 |
| Canvas | Canvas Scaler = **Scale With Screen Size**，參考解析度 1920 × 1080 |


*目標進度條：*
```
GoalBar   ← 底：半透明黑（代表 100%）
└─ GoalFill ← 上：金色（代表目前進度）
```
`GoalFill` 的 Image：**Image Type = Filled**、**Fill Method = Horizontal**、**Fill Origin = Left**

```csharp
goalFill.fillAmount = Mathf.Clamp01((float)money / targetMoney);
```
- `(float)` 先轉小數，不然 1230 / 5000 整數相除 = 0
- `Mathf.Clamp01` 限制在 0 ~ 1
- 例：1230 ÷ 5000 = 0.246 → 填滿 24.6%

---

### 5-12. FEVER TIME（瘋狂灑幣）

| 位置 | `GameDirector.cs`（何時開始）、`CoinFactory.cs`（怎麼灑）、Canvas → **FeverText** |
|---|---|

**做什麼**
最後 10 秒錢幣大量掉落，給玩家最後衝刺的機會。

**特點**
| | 平常 (NORMAL) | FEVER (NORMAL) |
|---|---|---|
| 產生間隔 | 0.8 秒 | **0.15 秒** |
| 每次幾枚 | 1 | **2** |
| 金幣機率 | 10% | **25%** |
| 銀幣機率 | 30% | **40%** |

- 畫面出現 `!! FEVER TIME !!`，**放大縮小 + 彩虹變色**
- 播放 FEVER 音效，背景音樂**加速 1.2 倍**
- 錢幣產生高度錯開，不會排成一整排

**怎麼做的**

*導演決定「什麼時候」：*
```csharp
if (!fever && time <= feverTime) StartFever();   // fever 變數確保只觸發一次

void StartFever()
{
    fever = true;
    factory.StartFever();
    aud.PlayOneShot(feverSE);
    bgmSource.pitch = feverBgmPitch;          // 1.2
    feverText.gameObject.SetActive(true);
}
```

*Factory 決定「怎麼灑」：* 用 `? :`（三元運算子）切換數值。
```csharp
float nowInterval = IsFever ? feverInterval : interval;
float gRate       = IsFever ? feverGoldRate : goldRate;
```

*文字動畫：*
```csharp
float s = 1 + Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.15f;     // 1.0 ~ 1.15 倍
feverText.transform.localScale = Vector3.one * s;
feverText.color = Color.HSVToRGB(Mathf.Repeat(Time.time * 0.8f, 1f), 0.75f, 1f);  // 色相一直轉
```

---

### 5-13. 背景音樂與音效

| 位置 | `Assets/Audio`、`GameDirector`、`MenuController`、`PlayerController` |
|---|---|

**做什麼**
遊戲全程有背景音樂，接錢幣、FEVER、成功、失敗都有音效。

**特點**
| 檔案 | 用在哪 | 特點 |
|---|---|---|
| `bgm.wav` | 選單 + 遊戲 | 132 BPM 輕快循環，約 14.5 秒，頭尾接得起來；選單放慢 0.9 倍、FEVER 加快 1.2 倍 |
| `coin_se.wav` | 接銀幣 / 銅幣、選單點擊 | 兩個音「叮～」 |
| `gold_se.wav` | 接金幣 | 四個音往上，比較華麗 |
| `fever_se.wav` | FEVER 開始 | 快速上升琶音 + 和弦 |
| `win_se.wav` | 成功 | 上升勝利音 |
| `lose_se.wav` | 失敗 | 下降失落音 |

- 全部都是**用程式產生的**，沒有版權問題

**怎麼做的**
- **音效**：用 `AudioSource.PlayOneShot(clip)`，可以同時播很多個、不會互相切掉
- **背景音樂**：在 `Start()` **另外加一個 AudioSource** 專門播音樂

```csharp
bgmSource = gameObject.AddComponent<AudioSource>();
bgmSource.clip = bgm;
bgmSource.loop = true;          // 循環
bgmSource.volume = bgmVolume;   // 0.45，不會蓋過音效
bgmSource.Play();
```
> 為什麼要兩個？`Play()` 一次只能播一個 clip，如果音樂和音效共用，播音效時音樂會被切掉。

- 金幣用不同音效：
```csharp
aud.PlayOneShot(coin.value >= 1000 ? goldSE : coinSE);
```

---

### 5-14. 接到錢幣的特效（粒子 + 飄字）

| 位置 | `Prefabs/CatchEffect.prefab`、`Scripts/FloatingText.cs`、`PlayerController.CatchCoin()` |
|---|---|

**做什麼**
接到錢幣時噴出閃亮粒子，並飄出 `+1000` 這樣的文字。

**特點**
- 粒子和文字顏色**跟錢幣一樣**（金 / 銀 / 銅）
- **錢幣越值錢效果越大**：金幣 1.8 倍、銀幣 1.3 倍（字、粒子大小、速度），金幣多噴 40 顆、銀幣多噴 15 顆
- 金幣的字是 `+1000!`（多一個驚嘆號）
- 飄字會**先彈出放大到 1.5 倍再縮回**，有**黑色陰影**比較清楚
- 粒子會受重力往下掉、慢慢變小變透明
- 文字往上飄、淡出，而且**永遠正面對著攝影機**
- 都會自動刪除，不會越來越多

**怎麼做的**

*粒子 CatchEffect：* Particle System
| 設定 | 數值 |
|---|---|
| Looping | 關 |
| Emission | Burst：一次 24 顆 |
| Start Speed / Size / Lifetime | 2.5~5.5 / 0.1~0.25 / 0.4~0.8 秒 |
| Gravity Modifier | 1.2 |
| Color / Size over Lifetime | 淡出 / 變小 |
| 材質 `Sparkle` | URP Particles/Unlit，**Additive**（加亮） |

```csharp
float power = coin.value >= 1000 ? 1.8f : coin.value >= 100 ? 1.3f : 1f;   // 依價值加強

GameObject fx = Instantiate(catchEffectPrefab, pos, Quaternion.identity);
var ps = fx.GetComponent<ParticleSystem>();
var main = ps.main;
main.startColor = coin.effectColor;          // 換成錢幣的顏色
main.startSizeMultiplier *= power;           // 粒子變大
main.startSpeedMultiplier *= power;          // 噴得更遠
ps.Emit(Mathf.RoundToInt((power - 1f) * 50));// 額外多噴：金 40、銀 15
Destroy(fx, 1.5f);                           // 1.5 秒後自動刪除
```

*飄字 FloatingText：* 用程式產生一個 3D **TextMesh**。
```csharp
FloatingText.Create("+1000!", pos, coin.effectColor, power);   // power = 字的大小倍率

// 建立時：主文字 + 一個黑色的陰影文字（往右下、往後一點）
// 每一幀：
transform.rotation = Camera.main.transform.rotation;           // 面向攝影機
float pop = t < 0.15f ? Lerp(0, 1.5, t / 0.15)                 // 0 → 1.5 倍彈出
                      : Lerp(1.5, 1, (t - 0.15) / 0.15);        // 1.5 → 1 倍縮回
transform.localScale = Vector3.one * baseScale * pop;
transform.Translate(0, riseSpeed * Time.deltaTime, 0, Space.World);  // 往上飄
// 後半段淡出，1 秒後 Destroy
```

---

### 5-15. 結果畫面

| 位置 | GameScene → Canvas → **ResultPanel** |
|---|---|

**做什麼**
遊戲結束時顯示成功 / 失敗、金額、按鈕。

**特點**
- **SUCCESS!**（金色）或 **FAILED...**（灰藍色）
- 顯示 `Money $xxx / Goal $xxx`，破紀錄加上 `NEW RECORD!`
- **Restart**（橘）和 **Menu**（藍）兩個按鈕，也可以按 R / M
- 結果框放在**畫面上半部**、沒有暗色遮罩，**不會擋到小雞的成功 / 失敗動畫**

**怎麼做的**
- `ResultPanel`：全畫面透明 Image（擋住點擊），一開始 `SetActive(false)`
- `Box`：圓角白色 Image，Anchor 在**上方中間**，往下 150
- 按鈕：Image + **Button**，On Click () 分別設成 `GameDirector.Restart` 和 `GameDirector.BackToMenu`
- 需要場景裡有 **EventSystem**（用 `InputSystemUIInputModule`，配合新版 Input System）按鈕才點得到

```csharp
public void Restart()    => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
public void BackToMenu() => LevelManager.BackToMenu();
```

---

### 5-16. 選單

| 位置 | `Scenes/MenuScene`、`Scripts/MenuController.cs` |
|---|---|

**做什麼**
遊戲一開始的畫面，選擇要玩哪一關。

**特點**
- 畫面簡單：**標題 → 提示（Click a level or press 1 / 2 / 3）→ 三個關卡按鈕**，提示放在標題下面，不放在畫面最下面
- 每個按鈕只顯示：**關卡名稱**、**目標 / 時間**（例如 `$5000 / 60s`）、**最高分**
- 過關的關卡名字變成 `* EASY *`
- 背景和遊戲場景一樣，小雞在中間待機（會彈跳、不能移動）
- 選單音樂比遊戲慢一點（0.9 倍）
- 滑鼠點或按 1 / 2 / 3；按 Delete 清除紀錄

**怎麼做的**
- MenuScene 是**複製 GameScene** 後，刪掉 CoinFactory、GameDirector 和遊戲 UI，再加上選單 UI
- 小雞沒有導演可以通知，`PlayerController` 判斷 `director == null` 就不讀鍵盤，只播待機動畫
- 每個按鈕的 **On Click ()** 設成 `MenuController.SelectLevel`，數字分別填 **0、1、2**
- 開始時把關卡資料填進按鈕：

```csharp
nameTexts[i].text = (clear ? "* " : "") + lv.levelName + (clear ? " *" : "");
infoTexts[i].text = "$" + lv.targetMoney + "  /  " + lv.timeLimit + "s";
bestTexts[i].text = "Best $" + LevelManager.GetBest(lv);
buttonImages[i].color = lv.themeColor;
```

---

### 5-17. 關卡資料 (ScriptableObject)

| 位置 | `Assets/Levels/Level1_Easy`、`Level2_Normal`、`Level3_Hard`、`Scripts/LevelData.cs` |
|---|---|

**做什麼**
把每一關的設定（時間、目標、Factory 參數）存成獨立的檔案。

**特點**
- **改難度不用改程式**，點 `.asset` 檔在 Inspector 改數字就好
- **新增關卡也不用改程式**
- 選單和遊戲都讀同一份資料

**怎麼做的**
`LevelData` 繼承 **ScriptableObject**（可以存成檔案的資料）：
```csharp
[CreateAssetMenu(fileName = "Level", menuName = "CH8/Level Data")]   // 右鍵選單可以建立
public class LevelData : ScriptableObject
{
    public string levelName;  public Color themeColor;
    public float timeLimit;   public int targetMoney;
    public float interval;    public float speed;  public float goldRate;  public float silverRate;
    public float speedUpPerSecond;  public float maxSpeed;
    public float feverTime;   public float feverInterval;  public int feverCoinsPerSpawn;
    public float feverGoldRate;     public float feverSilverRate;
}
```

**新增第 4 關：**
1. `Assets/Levels` 按右鍵 → **Create → CH8 → Level Data**，填數值
2. 打開 MenuScene，點 MenuController，把它加進 `Levels` 陣列
3. 複製一個 LevelButton，把裡面的文字 / 圖片拖進 MenuController 對應的陣列
4. 按鈕 On Click 的數字改成 `3`

---

### 5-18. 場景切換 (LevelManager)

| 位置 | `Scripts/LevelManager.cs` |
|---|---|

**做什麼**
把選單選的關卡「帶到」遊戲場景。

**特點**
- 換場景時，場景裡的物件都會被刪掉，但 **static 變數不會**
- 不需要放在任何物件上（static class）

**怎麼做的**
```csharp
public static class LevelManager
{
    public static LevelData Current;             // 目前選的關卡

    public static void StartLevel(LevelData level)
    {
        Current = level;                          // 1. 記住關卡
        SceneManager.LoadScene("GameScene");      // 2. 換場景
    }
    public static void BackToMenu() => SceneManager.LoadScene("MenuScene");
}
```
GameScene 的導演在 `Start()` 讀 `LevelManager.Current`。

> 場景要能切換，**File → Build Profiles**（Build Settings）裡要有 MenuScene（第 0 個）和 GameScene（第 1 個）。

---

### 5-19. 最高分紀錄 (PlayerPrefs)

| 位置 | `LevelManager.cs`（存 / 讀）、`GameDirector.EndGame()`（結束時存）、`MenuController`（顯示） |
|---|---|

**做什麼**
記住每一關的最高分和有沒有過關。

**特點**
- **關掉遊戲再開也還在**
- 每一關分開記
- 破紀錄才更新，結果畫面顯示 `NEW RECORD!`
- 選單按 Delete 可以清除

**怎麼做的**
PlayerPrefs 是 Unity 內建的小型存檔，用「名字 → 數字」的方式存：
| 方法 | 用途 |
|---|---|
| `PlayerPrefs.SetInt("名字", 數字)` | 存 |
| `PlayerPrefs.GetInt("名字", 預設)` | 讀 |
| `PlayerPrefs.DeleteKey("名字")` | 刪 |
| `PlayerPrefs.Save()` | 立刻寫入 |

名字用關卡檔名：`best_Level2_Normal`、`clear_Level2_Normal`
```csharp
if (money > GetBest(level)) PlayerPrefs.SetInt(level.BestKey, money);  // 破紀錄才存
if (success) PlayerPrefs.SetInt(level.ClearKey, 1);                    // 過關
PlayerPrefs.Save();
```

---

### 5-20. 光影與後製效果

| 位置 | **Directional Light**、**Global Volume** |
|---|---|

**做什麼**
讓畫面有陰影、光暈，看起來更立體、更漂亮。

**特點**
- 暖白色陽光，**柔和陰影**（小雞、樹、錢幣都有影子）
- 環境光用三色（天空藍、地平線、地面），陰影不會黑成一片
- **Bloom**：亮的東西（太陽、金幣）會發光
- **Vignette**：畫面四周稍微變暗，視線集中在中間
- **Tonemapping**：顏色更自然

**怎麼做的**
- Directional Light：顏色 (1, 0.96, 0.88)、強度 1.3、Shadow Type = Soft、旋轉 (50, -30, 0)
- Lighting → Environment Lighting：Source = **Gradient**
- Global Volume：Is Global 打勾，Profile = `Settings/SampleSceneProfile`
- Main Camera：Rendering → **Post Processing** 打勾

---

### 5-21. 得分特效

| 位置 | `GameDirector.AddMoney()` / `UpdateEffects()`、`PlayerController.CatchCoin()`、Canvas → **MoneyPanel/GainText**、**FlashImage** |
|---|---|

**做什麼**
接到錢幣時給玩家很明顯的回饋，一看就知道「得分了！」，金幣特別爽快。

**特點**
| 效果 | 銅幣 | 銀幣 | 金幣 |
|---|---|---|---|
| 3D 飄字（接到的位置） | `+10` | `+100`（1.3 倍） | `+1000!`（1.8 倍） |
| 粒子爆發 | 24 顆 | 39 顆、1.3 倍大 | 64 顆、1.8 倍大 |
| 音效 | 叮～ | 叮～ | 華麗音效 |
| 左上金錢放大 + 閃白 | ✔ | ✔ | ✔ |
| 金錢旁 `+金額` 往上飄 | ✔ | ✔ | ✔ |
| 小雞跳一下 | ✔ | ✔ | ✔ |
| **全畫面金光** | | | ✔ |
| **攝影機晃動** | | | ✔ |

- 連續接到很多枚時，金錢旁的數字會**加總**（例如 `+1110`），不會一直閃來閃去

**怎麼做的**

*1. 金錢放大 + 閃白：* `moneyPunch` 加分時設成 1，每一幀慢慢回到 0。
```csharp
moneyPunch = Mathf.MoveTowards(moneyPunch, 0, Time.deltaTime * 3f);
moneyText.transform.localScale = Vector3.one * (1 + 0.5f * moneyPunch);              // 最大 1.5 倍
moneyText.color = Color.Lerp(new Color(1f, 0.88f, 0.3f), Color.white, moneyPunch);  // 白 → 金
```

*2. 金錢旁 `+金額`：* `GainText` 是 MoneyPanel 的子物件（放在面板右邊外面）。
```csharp
// AddMoney：0.9 秒內又得分就加總
gainSum = gainTimer > 0 ? gainSum + value : value;
gainTimer = 0.9f;
gainText.text = "+" + gainSum;

// 每一幀：往上飄 40、先放大再縮小、最後淡出
float t = 1 - gainTimer / 0.9f;
rt.anchoredPosition = new Vector2(x, -10 + t * 40);
```

*3. 全畫面金光：* `FlashImage` 是一張蓋滿整個畫面的金色 Image，放在 Canvas 最底層（不擋其他 UI），平常透明度 0。
```csharp
if (value >= 1000) flashAlpha = 0.45f;                                  // 接到金幣
flashAlpha = Mathf.MoveTowards(flashAlpha, 0, Time.deltaTime * 1.5f);   // 0.3 秒淡掉
flashImage.color = new Color(1f, 0.85f, 0.3f, flashAlpha);
```

*4. 攝影機晃動：* 記住攝影機原本的位置，晃動時加上隨機偏移，越來越小。
```csharp
if (value >= 1000) shakeTimer = 0.25f;
cam.transform.position = camBasePos + Random.insideUnitSphere * shakePower * (shakeTimer / 0.25f);
```

---

### 5-22. 開場：操作說明 + 倒數

| 位置 | GameScene → Canvas → **StartPanel**、`GameDirector.UpdateCountdown()` / `BeginGame()` |
|---|---|

**做什麼**
遊戲一開始先在畫面中間告訴玩家怎麼玩，倒數完才開始，玩家不會一進來就手忙腳亂。

**特點**
- 顯示 **HOW TO PLAY**：
  - `Move : W A S D / Arrow Keys`
  - `Gold $1000  Silver $100  Copper $10`（三種顏色）
  - `Goal $5000 in 60 s`（**會依關卡自動改**）
  - `Esc : Menu   Space : Skip`
- 下面大大的 **3 → 2 → 1 → GO!**，每個數字有音效、會彈跳
- 倒數時**小雞不能動、錢幣不會掉、時間不會減少**
- 按 **Space / Enter** 可以跳過
- GO! 之後說明框消失，只剩 GO! 放大 0.6 秒

**怎麼做的**
- `StartPanel`：半透明深藍圓角 Image，放在畫面中間偏上（不擋小雞）
- 子物件：TitleText、MoveText、CoinText（用 **Rich Text** `<color=#FFD54A>` 做不同顏色）、GoalText、KeyText、CountdownText

*開始時先暫停：*
```csharp
factory.enabled = false;     // 錢幣先不要掉
startPanel.SetActive(true);
startInfoText.text = "Goal  $" + targetMoney + "  in  " + timeLimit + " s";   // 依關卡
```

*小雞怎麼知道不能動？* 導演提供 `IsPlaying`，小雞只有在 `IsPlaying` 時才讀鍵盤：
```csharp
public bool IsPlaying => started && !IsGameOver;
```

*倒數：*
```csharp
countdown -= Time.deltaTime;
int n = Mathf.CeilToInt(countdown);        // 2.7 → 3、1.2 → 2 …
if (n != lastCount && n > 0)               // 數字變了才更新、播音效
{
    countdownText.text = n.ToString();
    aud.PlayOneShot(countSE);
}
if (countdown <= 0) BeginGame();
```

*開始：*
```csharp
started = true;
factory.enabled = true;          // 開始掉錢幣
aud.PlayOneShot(goSE);
countdownText.text = "GO!";      // 其他說明藏起來，GO! 顯示 0.6 秒
```

---

## 6. 想調整什麼，改哪裡

> ⚠️ **Play 中改的數字停止後會還原**，要在停止時改，改完 `Ctrl + S`。

| 想要… | 改哪裡 |
|---|---|
| 某一關的時間 / 目標 | `Assets/Levels/該關` → `Time Limit` / `Target Money` |
| 錢幣多一點 / 少一點 | 關卡 → `Interval`（越小越多） |
| 錢幣快一點 / 慢一點 | 關卡 → `Speed`、`Speed Up Per Second`、`Max Speed` |
| 金幣多一點 | 關卡 → `Gold Rate` |
| FEVER 早一點開始 | 關卡 → `Fever Time` |
| FEVER 更瘋 | 關卡 → `Fever Interval` 小一點、`Fever Coins Per Spawn` 大一點 |
| 關卡名稱 / 按鈕顏色 | 關卡 → `Level Name` / `Theme Color` |
| 小雞跑快一點 | `Prefabs/Player` → `Move Speed` |
| 比較容易接到 | `Prefabs/Player` → `Catch Radius` |
| 場地範圍 | `Player` 的 `Limit X / Min Z / Max Z` + GameScene `CoinFactory` 的 `Min X / Max X / Min Z / Max Z` |
| 錢幣價值 | `Prefabs/GoldCoin` 等 → `Value` |
| 音樂大小聲 | GameDirector / MenuController → `Bgm Volume` |
| 攝影機角度 | Main Camera → Position / Rotation |
| 直接 Play GameScene 用哪一關 | GameDirector → `Default Level` |
| 開場倒數幾秒 | GameDirector → `Countdown Time` |
| 金幣畫面晃多大 | GameDirector → `Shake Power`（0 = 不晃） |

---

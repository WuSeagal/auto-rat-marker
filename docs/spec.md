# Auto Rat Marker 規格書（v1.0，定案）

- 日期：2026-12-11
- 狀態：定案，已實作，等進遊戲驗收（§8）。
- 依據：2026-11-27 安裝版遊戲（Unity 2021.3.45）的程式。
- 不開 issue；commit 不加 `REF:`。

## 0. 總覽

| 項目 | 內容 |
|---|---|
| repo／mod ID | `auto-rat-marker` |
| 顯示名稱 | Auto Rat Marker |
| 功能 | 依基因與狀態，在老鼠格子右上角畫紅、綠、黃點；體重達標時在右下角打勾 |
| 改到遊戲的地方 | 物品格的疊加層，postfix `GameItemElement.UpdateMarkOverlay`；暫停選單多一顆按鈕，postfix `EscapeUIManager.OpenEscapeMenu`；設定視窗開啟前換區塊標題、開啟後記住視窗，prefix／postfix `ModConfigWindow.Open`；存檔中按 Esc 先關設定視窗，prefix `StoreUIManager.ResolveEscape` |
| 是否動到存檔 | 會：存檔多一筆 mod 設定文字。拿掉 mod 之後存檔照樣能讀（待驗收） |
| 權限 | 無（遊戲掃描器實測） |

## 1. 已定案事項

1. **名稱**
   - mod ID 和 repo 名都是 `auto-rat-marker`，顯示名稱是 `Auto Rat Marker`。
   - 不用 `auto-mouse-marker`：遊戲英文叫 Rat、中文叫老鼠，而且 "mouse marker" 容易被看成滑鼠游標工具。
   - ID 定了就不改。設定檔存在 `ModConfigs/<ID>.json`，工作坊項目也跟著 ID 走，改 ID 等於換成一個新 mod。
   - repo 公開。
2. **死掉的老鼠**
   - 紅點、綠點不亮。
   - 黃點看「死亡」開關。
   - 體重勾照常判斷：死掉不能繁殖，紅綠點只會干擾篩選；但體重跟賣肉有關，死掉仍有意義。
3. **預設值**
   - 紅綠開關全部關。
   - 門檻預填基準值 ±10%：
     - 一般能力：紅＝基準×0.9，綠＝基準×1.1。
     - 飢餓速度方向相反：紅＝基準×1.1，綠＝基準×0.9。
   - 黃點：患病開、挨餓開、死亡關。
   - 體重勾：關，門檻 400 克（跟遊戲自動屠宰機的預設值一樣）。
   - 還沒記錄過設定的存檔：沿用上次用的設定。
4. **專案資料夾結構**：以 repo 實際結構為準，見 §6。
5. **體重勾的樣子**：見 §3.2。顏色不用綠色，因為綠色已經代表「好基因」。
6. **設定存讀的自動測試**：要。`MarkerSettingsCodec` 是第三個純邏輯測試介面，見 §7.3。

## 2. 術語

見 repo 根目錄的 `CONTEXT.md`。

## 3. 功能

### 3.1 對象

- 有基因的動物物品：有 `ANIMAL_ITEM_TAG`，而且查得到 `AnimalSpecies`。目前只有老鼠。
- 所有物品格子畫面都畫，包括籠子、背包、儲物。
- 遊戲的除錯選單裡不畫，跟標記筆一樣。

### 3.2 點和勾的位置與樣子

- 單位：遊戲單位，1 單位 = `max(1, gridSize/16)`，預設是 1 像素。

**點**
- 每顆點是 5×5 的色塊，離上緣 2、離右緣 2，彼此間隔 1。
- 由左到右固定是紅、綠、黃，黃點最靠右上角。
- 錨點掛在 `middle` 的右上角（anchor／pivot 都是 (1,1)）。各點右緣到格子右緣的距離：黃 2、綠 8、紅 14。
- 框寬為 W 時，各點左緣的 x：紅 `W−19`、綠 `W−13`、黃 `W−7`；y 都是 2。
- 沒亮的點留空，不往右補位。
- 每顆亮起的點外圍有 1 單位描邊，顏色是調色盤 Black `#230F47`。相鄰兩點共用中間那一格描邊。
  - 加描邊的原因（/impeccable 審查）：淺色老鼠的毛跟點的亮度對比只有 1.04～1.37。描邊也讓三格的位置更好讀。
- 顏色都取自遊戲調色盤：
  - 紅 Red `#BE5A4C`
  - 綠 Green `#548100`
  - 黃 LightYellow `#93964A`
  - 黃點不用調色盤的 Yellow `#877400`：在紅綠色弱模擬下，它跟綠點的 ΔE 只有 3～4，等於同色；改用 LightYellow 後是 16 左右。

**跟標記筆的關係**
- 左上角留給標記筆，標記筆的點在 x=2～6。
- 最窄的老鼠（s，W=32）紅點從 x=13 開始，不會重疊。
- 老鼠圖每一格的中心都不透明，所以格子是滿格的長方形，點和勾不會畫到鄰格的物品上。

**顯示／隱藏**
- 照標記筆的規則：背景隱藏時一起隱藏；拖曳中的假影（`fakeMiddle`）也要畫。
- 可見度旗標用 Harmony 注入的私有欄位 `markHiddenWithBackground`、`fakePinOverlayVisible`。

**體重勾**
- 位置在右下角：勾本身 7×5，離下緣 2、離右緣 2。勾的左上角 x = `W−9`、y = `H−7`。
- 外圍 1 單位描邊，所以整張圖是 9×7，錨點 (1,0)。
- 勾本身用 White `#C4C4B0`，描邊用 Black `#230F47`。
- 形狀取自遊戲 checkbox 勾的筆畫，縮到 7×5（`#` 是勾本身）：

```
.....##
....##.
##.##..
.###...
..#....
```

- 勾會壓到老鼠尾巴，靠描邊分辨。
- 圖在執行時用 `Texture2D` 產生，point filter，不需要外部圖檔。

### 3.3 紅點、綠點規則

每項能力各有：紅點開關、紅點門檻、綠點開關、綠點門檻。兩條基因記為 A、B。

| | 一般能力（6 項，越高越好） | 飢餓速度（越低越好，方向相反） |
|---|---|---|
| 紅點亮 | `min(A,B) < 紅門檻`（任一條低於） | `max(A,B) > 紅門檻`（任一條高於） |
| 綠點亮 | `max(A,B) > 綠門檻`（任一條高於） | `min(A,B) < 綠門檻`（任一條低於） |

- 任一項有開的能力觸發，該色的點就亮（OR）。
- 紅、綠可以同時亮。
- 等於門檻不亮（嚴格大於／小於）。
- 比較前，基因照遊戲的顯示方式四捨五入：
  - 算法是 `Math.Round(gene * 100f)`，乘法在 float 裡做，捨入用 ToEven，跟遊戲的 `Mathf.Round(x * 100f) / 100f` 一致。
  - 門檻也換成百分位整數來比，避免畫面顯示 27.00 卻亮紅點。
- 一直顯示，不需要基因掃描器。
- 死掉的老鼠不亮紅點、綠點。
- 繁殖力的兩條基因在遊戲畫面上看不到（只顯示兩條平均的百分比），mod 照樣讀、照樣篩。

7 項能力與基準值：

| 能力 | 基準值 |
|---|---|
| 生長速度 | 1 |
| 飢餓速度 | 65 |
| 繁殖力 | 50 |
| 預期產仔數 | 3 |
| 免疫力 | 30 |
| 最大健康值 | 100 |
| 壽命 | 1 |

### 3.4 黃點規則

有三個開關，任一個有開而且狀態成立，黃點就亮。

| 開關 | 什麼時候成立 | 遊戲 tag |
|---|---|---|
| 患病 | 老鼠生病 | `ANIMAL_DISEASED_TAG` |
| 挨餓 | 飢餓值歸零；下次夜間結算仍是 0 就會餓死 | `ANIMAL_IS_STARVING_TAG` |
| 死亡 | 已經死了（遊戲沒記死因，不分病死或餓死） | `ANIMAL_IS_DEAD_TAG` |

### 3.5 體重勾規則

- 預設門檻 400 克。
- 體重開關有開，而且體重 ≥ 門檻，就打勾。這裡是「以上」，含等於；紅綠點則是嚴格大於／小於。
- 用遊戲顯示的整數克數比較：`Math.Round(weight)`，ToEven，跟提示框的 `Mathf.RoundToInt` 一致，避免畫面顯示 400 克卻沒打勾。
- 死掉的老鼠照常判斷。

### 3.6 設定

**存在哪裡**
- 每個存檔各自一組設定。存在存檔裡：`ModHelper.SetModData("auto-rat-marker", "settings", 文字)`，寫進 `PlayerStore.modData`，跟著存檔一起存。
- 畫面用遊戲的 Mods 設定視窗（`ModConfig`）。`ModConfig` 本身是全域檔 `ModConfigs/auto-rat-marker.json`，當作「上次用的設定」。

**從哪裡打開**
- 主選單：「Mods」畫面（遊戲本身的入口，只在主選單）。
- 存檔中：Esc 暫停選單裡「選項」下面多一顆「Auto Rat Marker」按鈕，打開同一個設定視窗。
  - 做法：Harmony postfix `EscapeUIManager.OpenEscapeMenu`，複製「選項」按鈕（用 onClick 綁的 `OnOption` 找，找不到再用名稱 `ButtonOption`），拿掉文字的在地化元件後改成 mod 名稱，按鈕所在的 `_EscapeMenu` 面板（固定 300×330、直向排版）高度加一格（按鈕高＋間距）。
  - 點下去跟「選項」一樣：先關暫停選單，再用 `ModConfigWindow.Open` 開設定視窗。遊戲的設定視窗本身支援存檔中開啟（放在 `meta` 圖層）。
  - mod 不能碰 `ModLoader`（掃描器的禁用類別），所以傳給 `ModConfigWindow.Open` 的 `LoadedMod` 是自己用 `Init` 拿到的 manifest 建的；設定視窗只讀 `Manifest.ID` 和 `Manifest.Name`。
  - 加按鈕失敗時只在 log 記一次錯誤、不往外拋，避免弄壞遊戲的暫停選單。
  - 存檔中開的設定視窗，遊戲設定成按 Esc 不會關（主選單會關），而且遊戲的 Esc 處理（`StoreUIManager.ResolveEscape`）不看這種視窗，按 Esc 會把暫停選單開在設定視窗上面。v0.2.0 起由 mod 自己處理：
    - prefix `StoreUIManager.ResolveEscape`，用 `EscapeKeyRule.Decide`（設定視窗開著？暫停選單在上面？正在輸入框打字？）決定：
      - 設定視窗沒開，或暫停選單疊在上面 → 交給遊戲
      - 正在輸入框打字 → 吃掉這次 Esc、視窗不關（跟主選單一樣，輸入框自己處理 Esc）
      - 其他 → 關掉設定視窗（跟按 X 一樣，沒套用的修改不留）
    - 吃掉 Esc 時把遊戲的 `lastEscapeResolvedFrame` 設成這一幀，同一幀第二次呼叫 `ResolveEscape` 不會再開暫停選單。
    - 設定視窗用 postfix `ModConfigWindow.Open` 的回傳值記住。

**各種情況**
- 載入存檔（`ModHook.OnGameLoadedEarly`，這時存檔資料已讀入、物品還沒生成）：
  - 存檔裡有記錄：用 `ConfigEntry<T>.Set` 把值填進設定視窗。`Set` 不會觸發 `OnModConfigApplied`，所以不會剛讀出來就寫回去。
  - 沒有記錄：沿用設定視窗目前的值（上次用的），並記進這個存檔。
  - 有記錄但讀不出來（版本比 mod 新、內容壞掉）：codec 拋出 `SettingsFormatException`；mod 接住後在 log 記警告，沿用上次用的設定，**不覆寫**該存檔的內容，留給新版 mod 讀。
- 新遊戲（`ModHook.OnNewGameStarted`）：把目前設定記進存檔。
- 在存檔裡改設定：按「套用」時（`OnModConfigApplied`）同時記進存檔。跟遊戲其他進度一樣，要等遊戲存檔才真的寫進檔案；沒存檔就離開，這次的修改不會留在該存檔。
- 在主選單改設定：只改到「上次用的設定」。
  - 判斷有沒有載入存檔，用 `StoreUIManager.Instance != null`，跟 `ModConfigWindow` 一樣。
  - 不能用 `PlayerStore.Instance` 判斷：它的 getter 會自己 new 一個。
- 存檔裡的設定文字帶版本號，格式是 `v=1;key=value;...`，key 見 `SettingKeys`。

**設定視窗的欄位**
- 每項能力一個區塊，共 7 個。每個區塊 4 個欄位：紅點開關、紅點門檻、綠點開關、綠點門檻。
- 欄位文字：
  - 一般能力：「紅點：任一條基因低於門檻」「綠點：任一條基因高於門檻」。
  - 飢餓速度方向相反：「紅點：任一條基因高於門檻」「綠點：任一條基因低於門檻」。
  - 「紅點」「綠點」幾個字用標記筆選單的做法上色：調色盤色與內文色混 35%。
- 門檻和體重門檻是**輸入框，不是滑桿**：
  - 有範圍的數字欄位在遊戲裡會畫成 224px 寬的滑桿，而且沒有數值顯示，拉不到 27.00 這種精確值。
  - 所以定義欄位時不給 min／max，範圍檢查改在 mod 內做。
  - 超出範圍的值夾回範圍內，並在 log 記警告：能力門檻 0～基準值×3；體重門檻 0～2000 的整數。
  - 門檻欄位的說明提示寫出基準值和可填範圍。
- 另有「黃點」區塊（患病、挨餓、死亡三個開關），以及「體重勾」區塊（開關、門檻）。

**名稱與翻譯**
- 能力名稱沿用遊戲自己的翻譯 key（`husbandry_stat_*`）。
  - 繁殖力用 `husbandry_tooltip_fertility`，去掉結尾的冒號。
  - 狀態名用 `husbandry_status_diseased`／`_starving`／`_dead`。
  - 這些名稱會跟玩家的遊戲語言一致。
- mod 自己的字串放在 `Localization/en.csv`、`Localization/zh.csv`（遊戲讀 `Localization/{語系碼}.csv`）。
  - 遊戲沒有繁體中文，`zh` 是簡體中文。
  - 其他語言退回英文。
- 區塊標題是 `ModConfig` 定義當下就固定的字串，而且 mod `Init` 時翻譯還沒載入。
  - 所以 `Init` 先用英文定義。
  - 開設定視窗前（Harmony prefix `ModConfigWindow.Open`）換成遊戲語言再定義一次（同 key 重新定義會保留值和順序）。
- mod 不自己寫檔。上次用的設定由遊戲存在 `ModConfigs/auto-rat-marker.json`，存檔內的設定由遊戲的存檔流程寫入。

### 3.7 刷新時機

- 老鼠格子重畫時：postfix `GameItemElement.UpdateMarkOverlay`。遊戲重畫、背景隱藏、拖曳假影切換時都會呼叫它。
- 按「套用」改完設定後（`OnModConfigApplied`）。
- 載入存檔、套用該存檔的設定之後（`OnGameLoadedEarly`）。
- 一天之中的時間點：`OnWakingUpLate`、`OnShutterOpenedLate`、`OnShutterClosedLate`、`OnReturningStoreLate`。生病、挨餓、死亡、體重多半在夜間結算時改變；`OnHandlingNightlyServicesLate` 比老鼠的日結早觸發，所以不掛它，醒來（`OnWakingUpLate`）時再重畫。
- 滑鼠移到老鼠上、提示框產生時（`OnCreateTooltipLate`），重畫那一隻。
- 畫過的格子元素由 mod 自己記下來（被銷毀的會清掉），刷新時重畫它們，不呼叫遊戲的 private 方法。

## 4. 不在這次範圍

- 顯示繁殖力的兩條基因。
- 提示框圖例，例如「紅點：免疫力低於 27」。使用者 2026-12-11 決定這次不做，進遊戲測完再議。
- 上架工作坊：由使用者自己做，步驟見 `docs/workshop.md`。

## 5. 與遊戲其他功能、其他 mod 的關係

- 標記筆照常運作：mod 不讀、不改 `ANIMAL_MARK_STRING`，只避開左上角的位置。
- 不改老鼠的圖、格子形狀、物品名稱，籠子容量和擁擠度不受影響。
- manifest 沒有前置 mod。只要其他 mod 不移除遊戲的 `UpdateMarkOverlay`，點和勾會畫在其他 mod 的圖上方，位置規則不變。

## 6. 專案資料夾結構

```
auto-rat-marker/
  CONTEXT.md
  README.md
  Directory.Build.props              共用設定；遊戲路徑 GameDir
  Local.props.example                複製成 Local.props（不進 git）設定遊戲路徑
  AutoRatMarker.sln
  docs/spec.md、docs/workshop.md
  src/AutoRatMarker.Core/            純邏輯：判斷、設定、codec，不碰遊戲
  src/AutoRatMarker.Mod/             遊戲接線：IMod、Harmony patch、設定視窗、疊加層
  tests/AutoRatMarker.Core.Tests/    xUnit
  mod/                               manifest.xml、preview.png、Localization/en.csv、zh.csv
  tools/                             擷取老鼠圖、產生縮圖的 Python 腳本
  steam/                             工作坊上傳用的 vdf 範本
```

- Core 的原始碼直接編進單一的 `AutoRatMarker.dll`（Mod 專案用 linked `<Compile Include>`）。
  - 原因：遊戲會拒絕資料夾裡有 manifest 沒列出的 DLL。
  - Core 專案只給 xUnit 用。
- 建置：`dotnet build` 會把 DLL 和 `mod/` 的內容整理到 `artifacts/mod/auto-rat-marker/`，並安裝到 `<遊戲>\Mods\auto-rat-marker\`。加 `-p:InstallMod=false` 就不安裝。
- 遊戲路徑放在 `Local.props` 的 `GameDir`，或環境變數 `PROBABLY_STOLEN_DIR`，預設是 Steam 預設路徑。
- 遊戲 DLL 只在本機參考，不進 repo，也不隨 mod 發佈。Mod 專案用 `Private=false`；測試專案例外，見 §7.4。
- mod 資料夾的內容只有：
  - `AutoRatMarker.dll`
  - `manifest.xml`
  - `preview.png`（mod 列表與工作坊的縮圖，放在 mod 根目錄）
  - `Localization/en.csv`、`Localization/zh.csv`

## 7. 自動測試（xUnit，共 49 個：純邏輯 48 個＋manifest 1 個）

### 7.1 標記判斷：`MarkEvaluatorTests`（22 個）

介面：`MarkEvaluator.Evaluate(RatSnapshot rat, MarkerSettings settings) → MarkResult { Red, Green, Yellow, WeightCheck }`

| # | 設定 | 老鼠 | 預期 |
|---|---|---|---|
| 1 | 免疫力 紅開 27、綠開 35 | 免疫力 24.6／37.2 | 紅＋綠 |
| 2 | 免疫力 紅開 27 | 免疫力 27.00／30 | 不亮（等於不算低於） |
| 3 | 免疫力 綠開 35 | 免疫力 30／35 | 不亮（等於不算高於） |
| 4 | 全部關 | 患病、挨餓、900 克、基因極端 | 都不亮 |
| 5 | 免疫力 紅開 27、綠開 35 | 免疫力 26.996／35.004 | 不亮（四捨五入成 27.00／35.00） |
| 6 | 免疫力 綠開 26.12 | 免疫力 26.125／20 | 不亮（正好一半時捨入到偶數：26.12） |
| 7 | 飢餓速度 紅開 70、綠開 60 | 飢餓速度 71.9／58.4 | 紅＋綠 |
| 8 | 飢餓速度 紅開 70 | 飢餓速度 71.9／71.5 | 紅（任一條高於） |
| 9 | 飢餓速度 紅開 70 | 飢餓速度 65／69.99 | 不亮 |
| 10 | 飢餓速度 綠開 60 | 飢餓速度 58.4／59 | 綠（任一條低於） |
| 11 | 免疫力 紅開 27、最大健康值 紅開 90 | 免疫力 30／31、健康 85／110 | 紅（任一項觸發） |
| 12 | 黃：患病開 | 患病 | 黃 |
| 13 | 黃：患病關 | 患病 | 不亮 |
| 14 | 黃：挨餓開 | 挨餓 | 黃 |
| 15 | 免疫力 紅開 27；黃：死亡關 | 死亡、免疫力 20／20 | 都不亮（死掉不亮紅綠） |
| 16 | 同 #15，但死亡開 | 同 #15 | 只有黃 |
| 17 | 體重開 400 | 體重 400 | 打勾（以上含等於） |
| 18 | 體重開 400 | 體重 399.4 | 不勾（顯示 399） |
| 19 | 體重開 400 | 體重 399.6 | 打勾（顯示 400） |
| 20 | 體重開 401 | 體重 400.5 | 不勾（正好一半時捨入到偶數：400） |
| 21 | 體重關 | 體重 900 | 不勾 |
| 22 | 體重開 400；黃：死亡關 | 死亡、體重 450 | 只有打勾 |

### 7.2 預設值：`MarkerSettingsTests`（8 個）

- 7 項能力的預設門檻，每項一個 case：生長速度 0.9／1.1、繁殖力 45／55、預期產仔數 2.7／3.3、免疫力 27／33、最大健康值 90／110、壽命 0.9／1.1、飢餓速度 71.5／58.5。紅綠開關預設都關。
- 黃點預設：患病開、挨餓開、死亡關。體重勾預設關，門檻 400。

### 7.3 設定存讀：`MarkerSettingsCodecTests`（10 個）

介面：`MarkerSettingsCodec.Encode(MarkerSettings) → string`、`MarkerSettingsCodec.Decode(string) → MarkerSettings`

| # | 輸入 | 預期 |
|---|---|---|
| 1 | 一組改過的設定（含飢餓速度、黃點、體重），Encode 再 Decode | 跟原本完全相同；也確認它跟預設值不同 |
| 2 | 預設設定，Encode 再 Decode | 跟預設完全相同 |
| 3 | 版本號比 mod 新的文字（`v=2;...`） | 拋出 `SettingsFormatException` |
| 4～9 | `null`、空字串、不是設定格式的文字、沒有版本號、開關值不是 0／1、門檻不是數字 | 拋出 `SettingsFormatException` |
| 10 | 文字缺少某些 key、多出不認得的 key | 缺的用預設值，不認得的忽略 |

### 7.4 manifest：`ModManifestTests`（1 個）

- 用遊戲自己的 `ModLoader.ParseManifestForTools` 讀 `mod/` 資料夾，要被接受，且 ID、DLL 清單、權限（無）正確。
- 測試專案因此參考遊戲的 `Assembly-CSharp.dll`、`UnityEngine.CoreModule.dll`，而且要複製到測試輸出資料夾才載得到（不加 `Private=false`）。

### 7.5 Esc 鍵規則：`EscapeKeyRuleTests`（8 個）

| # | 情況 | 預期 |
|---|---|---|
| 1～4 | 設定視窗沒開（暫停選單、打字四種組合） | 交給遊戲 |
| 5 | 設定視窗開著、上面沒東西、沒在打字 | 關掉設定視窗 |
| 6 | 設定視窗開著、正在輸入框打字 | 視窗不關 |
| 7～8 | 設定視窗開著、暫停選單疊在上面（打字與否） | 交給遊戲 |

### 7.6 不寫自動測試、進遊戲驗

- 畫點和勾的位置
- 設定視窗
- 暫停選單的「Auto Rat Marker」按鈕（純 Unity UI 接線，xUnit 測不到）
- Esc 攔截的接線（`ResolveEscape` prefix、記住設定視窗）；判斷本身由 §7.5 測
- 刷新時機
- 讀寫存檔的時機

遊戲掃描器的結論已在遊戲外驗過：用遊戲自己的 `ModScanner.ScanWithInactiveBuilds`，配合遊戲 `Managed` 資料夾的 assembly 清單，掃整個 mod 資料夾，結果是未拒絕、權限無、0 finding。最近一次是遊戲 1.0.1.5、v0.2.0（含暫停選單按鈕與 `StoreUIManager.ResolveEscape` prefix）。

## 8. 進遊戲驗收清單

- 設了免疫力紅點門檻後，基因低於門檻的老鼠，右上第一格亮紅點（開基因掃描器對照數字）
- 飢餓速度的紅綠方向相反
- 患病、挨餓、死亡依開關亮黃點
- 標記筆的點仍在左上，沒被蓋住；最小的老鼠三顆點不重疊
- 改完設定按「套用」後，不用重開畫面就更新
- 存檔中按 Esc，「選項」下面有「Auto Rat Marker」按鈕，面板沒有溢出；點了打開設定視窗，套用後老鼠立刻更新；關掉再開一次 Esc，按鈕仍只有一顆、面板沒有越來越大
- 從 Esc 入口改的設定，遊戲存檔、回主選單、重新讀檔後還在
- 存檔中設定視窗開著時按 Esc：視窗關掉，不會跳出暫停選單；正在輸入框打字時按 Esc 只離開輸入框；視窗關掉後按 Esc 照常開暫停選單
- 體重達標的老鼠右下打勾（對照提示框的克數）
- 拖曳中的老鼠（假影）上也看得到點和勾
- 存檔 A、B 設不同門檻，來回切換後各自正確
- 新存檔沿用上次用的設定
- 改設定、遊戲存檔、重開遊戲後，設定還在
- 設定視窗的區塊標題和欄位文字跟遊戲語言一致（英文、簡中）
- 啟用時權限顯示「無」
- 拿掉 mod 後，存檔正常、老鼠恢復原樣
- 老鼠被旋轉時，點和勾的位置正確

## 9. 技術附錄

### 9.1 已確認

**專案與 manifest**
- 目標框架 `netstandard2.1`（Unity 2021.3.45，遊戲的 `netstandard` 是 2.1.0.0）。
- 參考遊戲自帶的 `0Harmony`（2.4.2）、`Assembly-CSharp`、`UnityEngine.CoreModule`、`UnityEngine.UI`、`Unity.TextMeshPro`、`Unity.Localization`（後兩個給暫停選單按鈕的文字用）。
- `manifest.xml` 的欄位：
  - `ID`、`Name`、`Author`、`ModVersion`、`Description`
  - `GameVersions/Version`：不填。填錯會在 mod 畫面出現版本不符的警告。
  - `Prerequisites/Mod`
  - `Assemblies/Assembly`：至少一個；是 mod 資料夾內的相對路徑，`.dll` 結尾，不可含 `..`。
  - `Capabilities/Capability`：`<Capabilities>` 元素必填，少了整個 mod 會被拒絕載入；不需要權限時寫空的 `<Capabilities />`。
- ID 規則：英數字、`_`、`-`、`.`，不能以 `.` 開頭，最多 64 字。

**mod 的載入**
- 要有一個實作 `IMod`（`Init`、`OnEnable`、`OnDisable`）的類別。
- 遊戲用 `harmony.PatchAll(assembly)` 自動套用 `[HarmonyPatch]`，Harmony ID 是 `mod.<ID>`。
- `Init` 是在遊戲載入 mod 的翻譯和圖片之前呼叫的。

**掃描器**
- 掃描器只禁止碰 mod 系統本身的 15 個類別（`ModLoader`、`ModTrust` 等）。
- `GameItemElement`、`ModConfigWindow`、`EscapeUIManager`、`StoreUIManager` 可以 patch（實掃確認）。
- 反射只能用在遊戲和 mod 自己的型別上。Harmony 的 `___欄位` 注入是 Harmony 在 patch 時做的，不算 mod 的 IL。

**畫面**
- 標記筆的點：`GameItemElement.PlaceMarkOverlayNode`，anchor 左上、5×5、偏移 (2, −2)，單位 `px = max(1, gridSize/16)`；掛在 `middle`（和 `fakeMiddle`）底下。
- 老鼠圖依體重選：xxl ≥1000、xl ≥600、l ≥400、m ≥180、其餘 s（`HusbandryHelper.GetAnimalSprite`）。
- 每種體型的圖每一格中心都不透明，格子形狀是滿格的長方形。
- 錨點貼在 `middle` 的右緣，旋轉時的行為跟標記筆一致。

**數值**
- 體重：`ANIMAL_WEIGHT_TAG`（float，單位克）；提示框用 `Mathf.RoundToInt` 顯示成整數。
- 自動屠宰機的老鼠體重滑桿是 100～1000 克，預設 400。
- 基因：提示框用 `Mathf.Round(x * 100f) / 100f` 顯示。
- `Mathf.Round(f)` 是 `(float)Math.Round(f)`，`Mathf.RoundToInt(f)` 是 `(int)Math.Round(f)`，兩者都是 ToEven（從 `UnityEngine.CoreModule` 反編譯確認）。

**存檔與設定**
- 跟存檔走的 mod 資料：`ModHelper.SetModData`／`GetModData`／`HasModData(modId, key)`，存在 `PlayerStore.modData`（`[ES3Serializable]`）。
- `PlayerStore.Instance` 不會是 null（getter 會自己 new），回主選單時遊戲會呼叫 `PlayerStore.ResetData()`。
- `OnGameLoadedEarly` 在 ES3 讀入 `playerStore` 之後、物品 decode 之前觸發。
- `ConfigEntry<T>.Set(T)` 可以用程式改設定視窗的值，值有變才存檔，不會觸發 `OnModConfigApplied`。
- `ModConfig.Define` 對同一個 key 重新定義時，後定義的取代先定義的（位置不變），值會從上次存的內容還原。
- `ModConfigWindow` 的欄位：bool 是開關；有範圍的數字是 224px 滑桿；沒範圍的數字是輸入框。
- mod 翻譯：`Localization/{語系碼}.csv`，每行 `key,value`，`#` 開頭是註解。找不到目前語系就退回 `en`。遊戲的語系碼有 `en`、`zh`（簡中）、`ja`、`ko`、`de`、`fr`、`es`、`it`、`pl`、`ptBR`、`ru`。
- mod 列表縮圖：先找 `Textures/Items/preview.png`，再找 mod 根目錄的 `preview.png`。工作坊版改用工作坊頁面的預覽圖。
- 遊戲沒有內建工作坊上傳工具，要用 steamcmd（appid 4348910）。

### 9.2 待進遊戲確認

- 老鼠被旋轉時，點和勾的位置是否正確。
- 拿掉 mod 後，存檔裡留下的 mod 資料是否無害。`modData` 是遊戲本身的欄位，預期無害。
- 「紅點」「綠點」字樣上色後，在設定視窗背景上的可讀性。

# Auto Rat Marker

A mod for **Probably Stolen** that marks every rat at a glance: red, green and yellow dots in the top-right corner for genes below or above your thresholds and for diseased, starving or dead rats, plus a check in the bottom-right corner once a rat reaches your target weight. No gene scanner needed, and each save keeps its own settings.

![Auto Rat Marker 預覽](mod/preview.png)

## 這個 mod 做什麼

在每個老鼠格子（籠子、背包、儲物）上自動畫標記，不需要基因掃描器。

**右上角三格**，位置固定，由左到右：

| 位置 | 顏色 | 什麼時候亮 |
|---|---|---|
| 第一格 | 紅 | 任一條基因比你設的門檻「差」 |
| 第二格 | 綠 | 任一條基因比你設的門檻「好」 |
| 第三格（最靠角落） | 淺黃 | 老鼠患病、挨餓或死亡（三個開關各自決定） |

**右下角的勾**：體重達到你設的克數以上時打勾。

**判斷方式**
- 飢餓速度是越低越好，所以它的紅點、綠點方向跟其他能力相反，mod 會自動處理。
- 基因照遊戲的顯示方式四捨五入到兩位小數後才比較；等於門檻不算。
- 體重用提示框顯示的整數克數比較。
- 死掉的老鼠不亮紅點、綠點。

**跟遊戲原有標記的關係**
- 左上角留給遊戲原本的標記筆，兩者不會互相蓋到。
- 沒亮的格子留空、不補位，所以看位置也能分辨是哪一種點。

## 下載

| 版本 | 下載 | 說明 |
|---|---|---|
| v0.2.0（預先發行） | [auto-rat-marker-v0.2.0.zip](https://github.com/WuSeagal/auto-rat-marker/releases/download/v0.2.0/auto-rat-marker-v0.2.0.zip) | [更新說明與安裝步驟](https://github.com/WuSeagal/auto-rat-marker/releases/tag/v0.2.0) |
| v0.1.0（預先發行） | [auto-rat-marker-v0.1.0.zip](https://github.com/WuSeagal/auto-rat-marker/releases/download/v0.1.0/auto-rat-marker-v0.1.0.zip) | [更新說明與安裝步驟](https://github.com/WuSeagal/auto-rat-marker/releases/tag/v0.1.0) |

所有版本：[Releases](https://github.com/WuSeagal/auto-rat-marker/releases)

## 安裝

**Steam 工作坊**：訂閱後，在遊戲主選單的「Mods」畫面啟用 Auto Rat Marker，然後重開遊戲。

**手動（用上面下載的 zip）**：
1. 找到遊戲安裝目錄：Steam 遊戲庫 → 對 Probably Stolen 按右鍵 →「管理」→「瀏覽本機檔案」。預設是 `C:\Program Files (x86)\Steam\steamapps\common\Probably Stolen`。
2. 打開裡面的 `Mods` 資料夾。沒有的話，先開一次遊戲，遊戲會自己建。
3. 打開 zip，把裡面的 `auto-rat-marker` 資料夾整個拖進 `Mods`。放好之後，這個檔案要存在：`<遊戲安裝目錄>\Mods\auto-rat-marker\manifest.xml`。
4. 開遊戲，到主選單的「Mods」畫面啟用 Auto Rat Marker，再重開遊戲。

**放錯位置的常見情況**
- 用「解壓縮全部」會多包一層，變成 `Mods\auto-rat-marker-v0.2.0\auto-rat-marker\`，遊戲只看 `Mods` 下一層，會找不到 mod。把裡面那層 `auto-rat-marker` 拉出來放到 `Mods` 底下即可。
- 更新版本時，先刪掉舊的 `Mods\auto-rat-marker` 資料夾，再放新的。
- 已經訂閱工作坊版就不要再手動放一份，同一個 mod 會出現兩份。

啟用時遊戲會列出 mod 要求的權限，這個 mod 是「無」。

## 設定

打開設定有兩個地方，打開的是同一個設定視窗：
- 主選單：「Mods」畫面 → Auto Rat Marker 的設定。
- 存檔中：按 Esc 開暫停選單 → 「選項」下面的「Auto Rat Marker」按鈕。設定視窗開著時按 Esc 會關掉它，跟按右上角 X 一樣，沒按「套用」的修改不會留（正在輸入框打字時，Esc 只會離開輸入框）。

改完按「套用」，畫面上的老鼠會立刻更新。

| 區塊 | 欄位 |
|---|---|
| 7 項能力各一個區塊（生長速度、飢餓速度、繁殖力、預期產仔數、免疫力、最大健康值、壽命） | 紅點開關、紅點門檻、綠點開關、綠點門檻 |
| 黃點 | 患病、挨餓、死亡三個開關 |
| 體重勾 | 開關、門檻（克） |

**門檻**
- 直接輸入數字。
- 能力門檻可填 0～基準值×3；體重門檻可填 0～2000。超出範圍會自動夾回範圍內。

**預設值**
- 紅綠點全部關。
- 門檻預填基準值 ±10%。
- 黃點：患病、挨餓開，死亡關。
- 體重勾：關，門檻 400 克（跟遊戲自動屠宰機的預設一樣）。

**每個存檔各自一組設定**
- 設定會存進存檔，切換存檔時跟著切換。
- 新存檔，或裝 mod 之前的舊存檔，會沿用你上次用的設定。
- 在存檔裡改了設定之後，要等遊戲存檔才會真的寫進檔案。

**語言**
- 能力名稱跟著遊戲語言。
- mod 自己的文字有英文與簡體中文，其他語言顯示英文。

## 開發

需求：
- .NET 8 SDK
- 本機已安裝 Probably Stolen（建置時要參考遊戲的 DLL）

設定遊戲路徑，二選一：
- 把 `Local.props.example` 複製成 `Local.props`，改裡面的 `GameDir`（`Local.props` 不進 git）。
- 設環境變數 `PROBABLY_STOLEN_DIR`。

都沒設的話，用 Steam 的預設安裝路徑。

```
dotnet test
dotnet build
```

- `dotnet test`：跑 xUnit 測試，包括標記判斷、預設值、設定存讀，以及用遊戲自己的 mod 載入器檢查 `mod/manifest.xml` 會不會被拒絕。測試專案會參考遊戲的 DLL，所以跟建置一樣要本機裝遊戲。
- `dotnet build`：
  - 把 mod 整理到 `artifacts/mod/auto-rat-marker/`，同時安裝到 `<遊戲>\Mods\auto-rat-marker\`。
  - 加 `-p:InstallMod=false` 就只整理、不安裝。
  - 遊戲開著的時候 DLL 被鎖住，安裝會失敗，請先關遊戲。

專案結構：

| 路徑 | 內容 |
|---|---|
| `src/AutoRatMarker.Core/` | 純邏輯（判斷、設定、codec），不碰遊戲 |
| `src/AutoRatMarker.Mod/` | 遊戲接線（`IMod`、Harmony patch、設定視窗、疊加層）。Core 的原始碼直接編進同一顆 `AutoRatMarker.dll` |
| `tests/AutoRatMarker.Core.Tests/` | xUnit 測試 |
| `mod/` | `manifest.xml`、`preview.png`、`Localization/` |
| `docs/spec.md` | 規格 |
| `docs/workshop.md` | 推上 Steam 工作坊的步驟 |
| `CONTEXT.md` | 術語表 |

`tools/` 的 Python 腳本用來從本機遊戲擷取老鼠圖、產生縮圖，需要 Pillow 和 UnityPy：

| 腳本 | 用途 |
|---|---|
| `tools/extract_rat_sprites.py <遊戲>\Probably Stolen_Data <輸出資料夾>` | 從遊戲資源擷取 20 張老鼠圖 |
| `tools/render_marks.py preview <老鼠圖資料夾> mod/preview.png` | 產生 mod 列表與工作坊用的縮圖 |
| `tools/render_marks.py sheet <老鼠圖資料夾> <輸出.png> <倍率>` | 產生各體型的標記對照圖 |

遊戲的 DLL 和美術都不在 repo 內。唯一的例外是 `mod/preview.png`，它是用遊戲的老鼠圖合成的縮圖。

## 授權

尚未選定。

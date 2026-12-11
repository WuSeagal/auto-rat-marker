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

## 安裝

- **Steam 工作坊**：訂閱後，在遊戲主選單的「Mods」畫面啟用 Auto Rat Marker，然後重開遊戲。
- **手動**：把 `auto-rat-marker` 資料夾（裡面有 `AutoRatMarker.dll`、`manifest.xml`、`preview.png`、`Localization/`）放進 `<遊戲安裝目錄>\Mods\`，再到「Mods」畫面啟用並重開遊戲。

啟用時遊戲會列出 mod 要求的權限，這個 mod 是「無」。

## 設定

在「Mods」畫面打開 Auto Rat Marker 的設定，改完按「套用」，畫面上的老鼠會立刻更新。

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

- `dotnet test`：跑純邏輯的 xUnit 測試，包括標記判斷、預設值、設定存讀。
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

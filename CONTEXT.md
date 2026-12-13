# CONTEXT：Auto Rat Marker 術語表

這個 mod 會在 Probably Stolen 的老鼠物品格上畫紅、綠、黃三種點和一個體重勾，讓玩家不用基因掃描器也能篩選老鼠。

命名（變數、類別、檔案、測試名稱）一律用下表的「程式用名」。

## 術語

| 詞 | 意思 | 程式用名 |
|---|---|---|
| 能力 | 7 項可遺傳的數值之一：生長速度、飢餓速度、繁殖力、預期產仔數、免疫力、最大健康值、壽命 | `Trait`（列舉）、`TraitInfo`（每項的基準值、方向、遊戲 tag） |
| 基因 | 每項能力有兩條，各一個數字。遊戲 tag 是 `{能力}_ALLELE_A`／`_ALLELE_B` | `Allele`；一對基因是 `AllelePair` |
| 基準值 | 該能力的物種預設值，例如免疫力 30、飢餓速度 65 | `BaseValue` |
| 越高越好／越低越好 | 只有飢餓速度越低越好，其餘 6 項越高越好。遊戲的 `HusbandryHelper.StatHigherIsBetter` 也是這樣定義 | `TraitInfo.HigherIsBetter` |
| 門檻 | 使用者設定的比較值，範圍 0～基準值×3 | `Threshold` |
| 能力規則 | 一項能力的紅點開關、紅點門檻、綠點開關、綠點門檻 | `TraitRule` |
| 紅點 | 右上第一格。有一條基因落在「差」的那一側 | `RedDot`（結果欄位 `MarkResult.Red`） |
| 綠點 | 右上第二格。有一條基因落在「好」的那一側 | `GreenDot`（結果欄位 `MarkResult.Green`） |
| 黃點 | 右上第三格、最靠角落。患病、挨餓或死亡（各自有開關） | `YellowDot`（結果欄位 `MarkResult.Yellow`） |
| 體重 | 老鼠重量，單位克。遊戲 tag 是 `ANIMAL_WEIGHT_TAG` | `Weight` |
| 體重勾 | 體重達到門檻時畫在右下角的勾 | `WeightCheck` |
| 體型 | 遊戲依體重換的老鼠圖尺寸：s／m／l／xl／xxl | `SizeStage`（目前程式沒用到，只在討論畫面時用） |
| 標記筆 | 遊戲原本的道具，在老鼠左上畫一個色點。這個 mod 不碰它，只避開它的位置 | 遊戲的 `AnimalMarkHelper` |
| 老鼠快照 | 從遊戲物品讀出、評估要用的資料：各能力的基因、體重、患病／挨餓／死亡 | `RatSnapshot` |
| 標記設定 | 全部能力規則、黃點三個開關、體重勾開關與門檻 | `MarkerSettings` |
| 標記結果 | 一隻老鼠該亮哪些點、要不要打勾 | `MarkResult` |
| 標記判斷 | 老鼠快照 ＋ 標記設定 → 標記結果，純邏輯、不碰遊戲 | `MarkEvaluator` |
| 設定文字 | 標記設定和存檔內文字的互轉，文字帶格式版本號 | `MarkerSettingsCodec` |
| Esc 鍵規則 | 存檔中按 Esc 時，該關設定視窗、只離開輸入框，還是交給遊戲，純邏輯、不碰遊戲 | `EscapeKeyRule` |
| 設定鍵 | 設定在存檔文字和遊戲設定視窗裡的 key，例如 `immunity.red.at`、`weight.at`（開關是 `<主體>`，門檻是 `<主體>.at`） | `SettingKeys` |

## 判斷規則摘要

- 比較前，基因先照遊戲的顯示方式四捨五入到兩位小數，體重先四捨五入到整數克（都是 ToEven，跟遊戲的 `Mathf.Round`、`Mathf.RoundToInt` 一樣）。
- 紅點、綠點用嚴格大於／小於：等於門檻不亮。體重勾用「以上」：等於門檻也打勾。
- 任一項有開的能力觸發，該色的點就亮。
- 死掉的老鼠不亮紅點和綠點；黃點看「死亡」開關；體重勾照常判斷。

## 存檔設定

- 每個存檔各自一組設定，存在存檔的 `PlayerStore.modData`，key 是 `auto-rat-marker:settings`（透過 `ModHelper.SetModData`／`GetModData`），內容是 `MarkerSettingsCodec` 產生的文字。
- 遊戲的 Mods 設定視窗本身存在全域檔 `ModConfigs/auto-rat-marker.json`。這個 mod 把它當作「上次用的設定」：
  - 載入一個還沒記錄過設定的存檔（新存檔，或裝 mod 之前的舊存檔）時，沿用上次用的設定，並記進這個存檔。
  - 載入已有記錄的存檔時，以存檔為準，並把設定視窗的值換成存檔的值。
- 在主選單改設定，只會改到「上次用的設定」。
- 存檔裡的設定文字讀不出來時（版本比 mod 新、內容壞掉），在 log 記警告，沿用上次用的設定，而且不覆寫該存檔的內容。

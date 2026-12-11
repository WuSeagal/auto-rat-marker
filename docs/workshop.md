# 推上 Steam 工作坊

遊戲沒有內建的工作坊上傳工具，要用 Valve 的 steamcmd 上傳。Probably Stolen 的 appid 是 `4348910`。

## 1. 安裝 steamcmd

- 從官方頁面下載：https://developer.valvesoftware.com/wiki/SteamCMD
- Windows 版下載 zip 後，解壓到例如 `C:\steamcmd`。
- 第一次執行 `C:\steamcmd\steamcmd.exe` 會自動更新，等它跑完出現 `Steam>` 提示，再輸入 `quit` 離開。

## 2. 產出要上傳的資料夾

在 repo 根目錄執行：

```
dotnet build -c Release -p:InstallMod=false
```

加 `-p:InstallMod=false` 是為了不把 mod 裝回本機 Mods 資料夾，否則訂閱工作坊版後同一個 mod 會有兩份（見第 6 步）。

`artifacts\mod\auto-rat-marker\` 就是要上傳的內容資料夾（contentfolder），裡面只有：

- `AutoRatMarker.dll`
- `manifest.xml`
- `preview.png`
- `Localization\en.csv`、`Localization\zh.csv`

上傳前確認裡面沒有 `.pdb` 或其他檔案。整個工作坊項目都會被遊戲的 mod 掃描器檢查。

## 3. 準備 vdf

1. 把 `steam/workshop_item.vdf.template` 複製一份，例如 `artifacts\workshop_item.vdf`。
2. 把裡面的 `<repo>` 換成 repo 的絕對路徑。

```
"workshopitem"
{
  "appid" "4348910"
  "publishedfileid" "0"
  "contentfolder" "<repo>\\artifacts\\mod\\auto-rat-marker"
  "previewfile" "<repo>\\artifacts\\mod\\auto-rat-marker\\preview.png"
  "visibility" "2"
  "title" "Auto Rat Marker"
  "description" "..."
  "changenote" "Version 0.1.0"
}
```

| 欄位 | 說明 |
|---|---|
| `publishedfileid` | `0` 代表建立新項目；之後更新時填工作坊項目的 ID |
| `visibility` | `2` 私人、`0` 公開、`1` 僅好友、`3` 不公開列出。第一次先用 `2` |
| `title`、`description` | 只在建立時需要；之後在工作坊頁面上改，更新時可以拿掉這兩行，避免蓋掉頁面上的修改 |
| `changenote` | 這一版的更新說明 |

## 4. 上傳

```
C:\steamcmd\steamcmd.exe +login <Steam 帳號> +workshop_build_item <vdf 的絕對路徑> +quit
```

- steamcmd 會問密碼和 Steam Guard 驗證碼。
- 上傳成功後，steamcmd 會把新項目的 ID 回寫到 vdf 的 `publishedfileid`。

## 5. 記下項目 ID

1. 第一次上傳成功後，把 vdf 裡的 `publishedfileid` 存到 `steam/workshop-id.txt`，並 commit。
2. 之後每次更新都用同一個 ID：把它填進 vdf 的 `publishedfileid`，再上傳。
3. 項目頁面：`https://steamcommunity.com/sharedfiles/filedetails/?id=<ID>`

## 6. 先私人測試，再公開

1. 用私人可見度上傳後，到項目頁面自己訂閱。
2. 訂閱之前，先把本機 `<遊戲>\Mods\auto-rat-marker\` 移到別處，避免同一個 ID 的 mod 出現兩份。
   - 開發時 `dotnet build` 會自動裝回這個資料夾；測工作坊版時，建置請加 `-p:InstallMod=false`。
3. 開遊戲：
   - 在「Mods」畫面確認載入的是工作坊版。
   - 確認啟用時的權限是「無」。
   - 照 `docs/spec.md` §8 的清單走一遍。
4. 沒問題後，到項目頁面把可見度改成公開。

## 掃描器

- 工作坊 mod 會被遊戲的 mod 掃描器檢查。用到檔案或網路權限的 mod，要等開發者驗證後才能啟用。
- 這個 mod 用遊戲自己的掃描器實測過：權限是「無」、0 個 finding，所以不需要等驗證。

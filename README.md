# Something Need Doing（繁中服移植版）

儲存並執行加強版巨集與 Lua 腳本，可以呼叫其他插件，做出複雜的自動化流程。

這是 [Jaksuhn/SomethingNeedDoing](https://github.com/Jaksuhn/SomethingNeedDoing) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 巨集沒有行數限制，可以循環執行
- 支援 Lua 腳本
- 可以搭配其他插件一起使用

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Something Need Doing** 並安裝。

## 使用方式

輸入 `/snd` 開啟視窗，新增或匯入巨集後執行。

| 指令 | 說明 |
|---|---|
| `/snd` | 開啟主視窗（完整指令是 `/somethingneeddoing`） |
| `/snd run <名稱>` | 執行巨集 |
| `/snd run loop <次數> <名稱>` | 重複執行巨集 |
| `/snd pause <名稱>` | 暫停 |
| `/snd resume <名稱>` | 繼續 |
| `/snd stop <名稱>` | 停止 |
| `/snd stop all` | 停止所有巨集 |
| `/snd status` | 開關執行狀態視窗 |

**注意**：匯入別人的腳本前，請先確認來源與內容。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：daemitus、croizat
- 原始 repo：[Jaksuhn/SomethingNeedDoing](https://github.com/Jaksuhn/SomethingNeedDoing)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [Jaksuhn/SomethingNeedDoing](https://github.com/Jaksuhn/SomethingNeedDoing) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.

# Grasshopper Tooltip Translate

Rhino 9 for macOS 的 Grasshopper 1 與 Grasshopper 2 繁體中文懸停翻譯電池。資料取自 [ZionW 的 Grasshopper 2 電池圖鑑](https://zionw.github.io/grasshopper2-atlas/)。

## 最新版 v0.14

從 [GitHub Releases](https://github.com/ZionW/Grasshopper-Tooltip-Translate/releases/latest) 下載 macOS 的 `.yak` 套件，在 Finder 雙擊，使用 Rhino 9.2 或相容新版安裝。套件同時包含 GH1 與 GH2。安裝後重啟 Rhino。

![Tooltip Translate 操作示範](docs/Grasshopper-Tooltip-Demo.gif)

## 手動安裝與使用

在 Display → Translate 拖入 Tooltip Translate，或雙擊空白處搜尋。圖示是雙對話框和雙向箭頭。不必接線。移除同一畫布最後一顆翻譯電池即可停用。分享含此元件的檔案時，收件人也需要安裝對應外掛。請勿同時啟動舊版 GH2Atlas 面板。

- GH1 使用 dist/GH1/AtlasGH1.gha，加入 Grasshopper 的元件資料夾或自訂載入目錄後重啟。透過原生提示事件加入翻譯。754 筆對照中，667 筆參考 GH2 功能，其餘為補寫的中文簡介。兩代功能可能有差異，請以實際接點及原文為準。
- GH2 使用 dist/GH2/AtlasTranslate.rhp，在 GH2 自訂外掛管理中加入。內含 1,425 筆資料，透過 GH2 原生提示窗顯示翻譯。電池本體每側最多預覽五個接點，其他請直接懸停。未收錄元件保留原生提示。

部分接點有專用說明，其餘採接點名稱與資料結構產生接線提示，部分專有名詞保留英文。所有查詢均在本機完成。

## 建置與驗證

使用 .NET 10 SDK，預設參照 /Applications/Rhino 9.app。GH1 以 net10.0 建置，GH2 以 net8.0 建置。

    dotnet build GH1/AtlasGH1.csproj -c Release
    dotnet build GH2/AtlasTranslate.csproj -c Release

GH1 測試 Divide Curve、Area、Move 的本體與接點。確認原文及數值保留。GH2 測試 Area、Sort、Churn，早期版本曾驗證懸停與停用行為。v0.14 已編譯，原生提示窗的顯示仍待 Rhino 介面驗證。尚未逐一驗證所有元件或其他 Rhino 版本。

## 語系

GH1 右鍵點電池、GH2 開啟電池的輸入面板，就能選擇繁體中文、日本語或 한국어。GH2 的下拉選單會直接儲存語系。接點專有名詞或原廠詳細說明可能保留英文。

## 說明顯示方式

GH1 以懸停顯示說明。GH2 可右鍵點 Tooltip Translate，在「說明顯示方式」選擇「懸停顯示」或「右鍵查看」。設定會隨 Grasshopper 文件儲存。右鍵模式下，短按電池即可開啟原生提示窗。

## 工具列預覽

啟用畫布上的 Tooltip Translate 後，把滑鼠停在 GH1 或 GH2 上方元件工具列或展開清單內的圖示，就能先用目前語系查看圖鑑收錄的元件用途。GH2 的畫布右鍵模式不影響工具列懸停預覽。

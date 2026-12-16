# Grasshopper Atlas Translate

Rhino 9 for macOS 的 Grasshopper 1 與 Grasshopper 2 繁體中文懸停翻譯電池。資料取自 [ZionW 的 Grasshopper 2 電池圖鑑](https://zionw.github.io/grasshopper2-atlas/)。

## 使用

在 Display → Atlas 拖入 Atlas Translate，或雙擊空白處搜尋。圖示是青綠對話框中的「中」字和橘色接點。不必接線。移除同一畫布最後一顆翻譯電池即可停用。分享含此元件的檔案時，收件人也需要安裝對應外掛。請勿同時啟動舊版 GH2Atlas 面板。

- GH1 使用 dist/GH1/AtlasGH1.gha，加入 Grasshopper 的元件資料夾或自訂載入目錄後重啟。透過原生提示事件加入翻譯。754 筆對照中，667 筆參考 GH2 功能，其餘為補寫的中文簡介。兩代功能可能有差異，請以實際接點及原文為準。
- GH2 使用 dist/GH2/AtlasTranslate.rhp，在 GH2 自訂外掛管理中加入。內含 1,425 筆資料，停留約 0.4 秒後顯示翻譯，翻譯可用時隱藏內建浮窗。電池本體每側最多預覽五個接點，其他請直接懸停。未收錄元件保留原生提示。

部分接點有專用說明，其餘採接點名稱與資料結構產生接線提示，部分專有名詞保留英文。所有查詢均在本機完成。

## 建置與驗證

使用 .NET 10 SDK，預設參照 /Applications/Rhino 9.app。GH1 以 net10.0 建置，GH2 以 net8.0 建置。

    dotnet build GH1/AtlasGH1.csproj -c Release
    dotnet build GH2/AtlasTranslate.csproj -c Release

GH1 測試 Divide Curve、Area、Move 的本體與接點。確認原文及數值保留。GH2 測試 Area、Sort、Churn，確認原生提示隱藏、移除最後一顆後關閉翻譯。尚未逐一驗證所有元件或其他 Rhino 版本。

## 語系

右鍵點 Atlas Translate，從「語系 / Language」選擇繁體中文、English、日本語或 한국어。選擇隨電池存進畫布檔。每張畫布放一顆即可。English 使用 Grasshopper 原生提示。日韓文元件用途取自圖鑑，接點專有名詞或原廠詳細說明可能保留英文。

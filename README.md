<p align="center"><img src="docs/konjac-icon.svg" width="128" alt="翻譯蒟蒻 icon"></p>

# 翻譯蒟蒻 Grasshopper Tooltip Translate

> Rhino GH1 & GH2 電池註釋翻譯蒟蒻電池：把它放上畫布，電池說明就懂中文。

[繁體中文](#繁體中文) | [English](#english) | [日本語](#日本語)

![Tooltip Translate demo](docs/Grasshopper-Tooltip-Demo.gif)

## 繁體中文

Rhino 9 for macOS 的 Grasshopper 1 與 Grasshopper 2 繁體中文懸停翻譯電池。資料取自 [ZionW 的 Grasshopper 2 電池圖鑑](https://zionw.github.io/grasshopper2-atlas/)。

### 最新版 v0.15

從 [GitHub Releases](https://github.com/ZionW/Grasshopper-Tooltip-Translate/releases/latest) 下載 macOS 的 `.yak` 套件，在 Finder 雙擊，使用 Rhino 9.2 或相容新版安裝。套件同時包含 GH1 與 GH2。安裝後重啟 Rhino。

### 手動安裝與使用

在 Display → Translate 拖入翻譯蒟蒻 Tooltip Translate，或雙擊空白處搜尋。圖示是一塊帶著笑臉的蒟蒻。不必接線。移除同一畫布最後一顆翻譯電池即可停用。分享含此元件的檔案時，收件人也需要安裝對應外掛。請勿同時啟動舊版 GH2Atlas 面板。

- GH1 使用 dist/GH1/AtlasGH1.gha，加入 Grasshopper 的元件資料夾或自訂載入目錄後重啟。透過原生提示事件加入翻譯。754 筆對照中，667 筆參考 GH2 功能，其餘為補寫的中文簡介。兩代功能可能有差異，請以實際接點及原文為準。
- GH2 使用 dist/GH2/AtlasTranslate.rhp，在 GH2 自訂外掛管理中加入。內含 1,425 筆資料，透過 GH2 原生提示窗顯示翻譯。電池本體每側最多預覽五個接點，其他請直接懸停。未收錄元件保留原生提示。

部分接點有專用說明，其餘採接點名稱與資料結構產生接線提示，部分專有名詞保留英文。所有查詢均在本機完成。

### 建置與驗證

使用 .NET 10 SDK，預設參照 /Applications/Rhino 9.app。GH1 以 net10.0 建置，GH2 以 net8.0 建置。

    dotnet build GH1/AtlasGH1.csproj -c Release
    dotnet build GH2/AtlasTranslate.csproj -c Release

GH1 測試 Divide Curve、Area、Move 的本體與接點。確認原文及數值保留。GH2 測試 Area、Sort、Churn，早期版本曾驗證懸停與停用行為。v0.15 已在 Rhino 9 中確認電池名稱與 GH1、GH2 圖示正常繪製，原生提示窗的顯示仍待 Rhino 介面驗證。尚未逐一驗證所有元件或其他 Rhino 版本。

### 語系

GH1 右鍵點電池、GH2 開啟電池的輸入面板，就能選擇繁體中文、日本語或 한국어。GH2 的下拉選單會直接儲存語系。接點專有名詞或原廠詳細說明可能保留英文。

### 說明顯示方式

GH1 以懸停顯示說明。GH2 可右鍵點翻譯蒟蒻 Tooltip Translate，在「說明顯示方式」選擇「懸停顯示」或「右鍵查看」。設定會隨 Grasshopper 文件儲存。右鍵模式下，短按電池即可開啟原生提示窗。

### 工具列預覽

啟用畫布上的翻譯蒟蒻 Tooltip Translate 後，把滑鼠停在 GH1 或 GH2 上方元件工具列或展開清單內的圖示，就能先用目前語系查看圖鑑收錄的元件用途。GH2 的畫布右鍵模式不影響工具列懸停預覽。

## English

A tooltip translation component for Grasshopper 1 and Grasshopper 2 in Rhino 9 for macOS. It shows component descriptions in Traditional Chinese, Japanese or Korean when you hover over them. The data comes from [ZionW's Grasshopper 2 component atlas](https://zionw.github.io/grasshopper2-atlas/).

### Latest version: v0.15

Download the macOS `.yak` package from [GitHub Releases](https://github.com/ZionW/Grasshopper-Tooltip-Translate/releases/latest), double-click it in Finder and install it with Rhino 9.2 or a later compatible version. The package includes both the GH1 and GH2 plug-ins. Restart Rhino after installation.

### Manual installation and use

Drag 翻譯蒟蒻 Tooltip Translate onto the canvas from Display → Translate, or double-click an empty area and search for it. The icon is a smiling block of konjac jelly. No wiring is needed. To turn translation off, remove the last 翻譯蒟蒻 Tooltip Translate component from that canvas. Anyone who receives a file containing this component also needs the matching plug-in. Do not run the old GH2Atlas panel at the same time.

- **GH1:** Add `dist/GH1/AtlasGH1.gha` to the Grasshopper components folder or a custom load folder, then restart. Translations are added through the native tooltip event. Of the 754 entries, 667 are based on GH2 functionality and the rest are separately written Chinese summaries. The two generations may behave differently, so rely on the actual ports and the original text.
- **GH2:** Add `dist/GH2/AtlasTranslate.rhp` in GH2's custom plug-in manager. It contains 1,425 entries and shows translations in the native GH2 tooltip. The tooltip for a component body previews up to five ports per side; hover over the other ports individually. Components without an entry keep their native tooltip.

Some ports have dedicated descriptions. For the others, wiring hints are generated from the port name and data structure, and some technical terms stay in English. All lookups run locally.

### Language

In GH1, right-click the component. In GH2, open the component's input panel. Then choose 繁體中文 (Traditional Chinese), 日本語 (Japanese) or 한국어 (Korean) under **語系 / Language**. The GH2 drop-down saves your choice immediately. Technical port terms and detailed vendor descriptions may remain in English.

### How descriptions appear

GH1 shows descriptions on hover. In GH2, right-click 翻譯蒟蒻 Tooltip Translate and open **說明顯示方式** (description display), then choose **懸停顯示** (show on hover) or **右鍵查看** (show on right-click). The setting is saved with the Grasshopper document. In right-click mode, a short right-click on a component opens the native tooltip.

### Toolbar preview

With 翻譯蒟蒻 Tooltip Translate active on the canvas, hover over an icon in the GH1 or GH2 component toolbar, or in an expanded list, to see what a component in the atlas does in the current language. GH2's right-click mode does not affect toolbar previews.

### Build and verification

Building requires the .NET 10 SDK and references `/Applications/Rhino 9.app` by default. GH1 targets net10.0 and GH2 targets net8.0.

    dotnet build GH1/AtlasGH1.csproj -c Release
    dotnet build GH2/AtlasTranslate.csproj -c Release

GH1 was tested on the bodies and ports of Divide Curve, Area and Move, confirming that the original text and values are preserved. GH2 was tested with Area, Sort and Churn; hover and disable behaviour was verified in earlier versions. In v0.15 the component names and the GH1 and GH2 icons were checked in Rhino 9, but the native tooltip display has yet to be verified in the Rhino interface. Not every component or other Rhino version has been tested.

## 日本語

Rhino 9 for macOS の Grasshopper 1 と Grasshopper 2 で使える、ツールチップ翻訳コンポーネントです。コンポーネントにマウスを重ねると、説明を繁体字中国語、日本語、韓国語で表示します。データは [ZionW の Grasshopper 2 コンポーネント図鑑](https://zionw.github.io/grasshopper2-atlas/)に基づいています。

### 最新版 v0.15

[GitHub Releases](https://github.com/ZionW/Grasshopper-Tooltip-Translate/releases/latest) から macOS 用の `.yak` パッケージをダウンロードし、Finder でダブルクリックして、Rhino 9.2 以降の互換バージョンでインストールしてください。GH1 用と GH2 用の両方が含まれています。インストール後は Rhino を再起動してください。

### 手動インストールと使い方

Display → Translate から 翻譯蒟蒻 Tooltip Translate をキャンバスにドラッグするか、空白部分をダブルクリックして検索します。アイコンは笑顔のこんにゃくです。配線は不要です。同じキャンバスにある最後の 翻譯蒟蒻 Tooltip Translate を削除すると、翻訳は無効になります。このコンポーネントを含むファイルを共有する場合は、受け取る側にも対応するプラグインが必要です。旧版の GH2Atlas パネルとは同時に使用しないでください。

- **GH1:** `dist/GH1/AtlasGH1.gha` を Grasshopper のコンポーネントフォルダー、または独自の読み込みフォルダーに追加して再起動します。翻訳は標準のツールチップイベントを通じて追加されます。754 件のうち 667 件は GH2 の機能を参考にしており、残りは個別に書き起こした中国語の概要です。GH1 と GH2 では機能が異なる場合があるため、実際の端子と原文を優先してください。
- **GH2:** `dist/GH2/AtlasTranslate.rhp` を GH2 のカスタムプラグイン管理画面で追加します。1,425 件のデータを収録し、GH2 標準のツールチップに翻訳を表示します。コンポーネント本体では片側につき最大 5 つの端子を表示します。残りの端子は個別にマウスを重ねて確認してください。未収録のコンポーネントでは標準のツールチップがそのまま表示されます。

一部の端子には専用の説明があります。それ以外は端子名とデータ構造から接続のヒントを生成し、一部の専門用語は英語のまま表示します。検索処理はすべてローカルで行われます。

### 言語の切り替え

GH1 ではコンポーネントを右クリックし、GH2 ではコンポーネントの入力パネルを開きます。**語系 / Language** から繁體中文（繁体字中国語）、日本語、한국어（韓国語）を選択できます。GH2 のドロップダウンで選んだ言語はすぐに保存されます。端子の専門用語や開発元による詳しい説明は、英語のまま表示されることがあります。

### 説明の表示方法

GH1 ではマウスを重ねると説明が表示されます。GH2 では 翻譯蒟蒻 Tooltip Translate を右クリックし、**說明顯示方式**（説明の表示方法）から **懸停顯示**（マウスを重ねて表示）または **右鍵查看**（右クリックで表示）を選びます。設定は Grasshopper ファイルに保存されます。右クリックモードでは、コンポーネントを短く右クリックすると標準のツールチップが開きます。

### ツールバーでのプレビュー

キャンバス上で 翻譯蒟蒻 Tooltip Translate を有効にした状態で、GH1 または GH2 のコンポーネントツールバーや展開したリストのアイコンにマウスを重ねると、図鑑に収録されたコンポーネントの用途を現在の言語で確認できます。GH2 の右クリックモードは、ツールバーのプレビューには影響しません。

### ビルドと検証

.NET 10 SDK を使用し、既定では `/Applications/Rhino 9.app` を参照します。GH1 は net10.0、GH2 は net8.0 向けにビルドします。

    dotnet build GH1/AtlasGH1.csproj -c Release
    dotnet build GH2/AtlasTranslate.csproj -c Release

GH1 では Divide Curve、Area、Move の本体と端子をテストし、原文と数値が保持されることを確認しました。GH2 では Area、Sort、Churn をテストし、以前のバージョンでホバー表示と無効化の動作を確認しています。v0.15 では Rhino 9 でコンポーネント名と GH1・GH2 のアイコンが正しく描画されることを確認しましたが、標準ツールチップの表示は Rhino の画面上でまだ検証していません。すべてのコンポーネントや、ほかの Rhino バージョンを個別に検証したわけではありません。

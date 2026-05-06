# windows-media-player

[cite_start]一個基於 C# Windows Forms 開發的進階多媒體播放器。本專案為視窗程式設計 (II) 課程的多媒體播放練習，透過匯入強大的 Windows Media Player COM 元件，讓應用程式具備播放 MP4、WMV、AVI 等多種影音格式的能力。

## 畫面截圖

![多媒體播放器介面](screenshots/media_player_main.png)

## 核心功能

- **多格式檔案支援**：內建 `OpenFileDialog` 對話方塊，支援過濾並載入 `.wmv`、`.mp4`、`.avi` 等常見影音格式。
- **自訂播放控制介面**：完全隱藏 Windows Media Player 預設的控制列，改為由開發者自訂的 UI 按鈕（播放、暫停、停止）來主導控制權。
- **完美支援暫停與接續**：解決了單純 WAV 播放器無法暫停的問題，可隨時暫停影片並於原位接續播放。

## 開發技術亮點

本專案展示了整合外部 COM 元件與進階屬性控制的技巧：

1. **COM 元件整合 (`wmp.dll`)**：
   突破 Windows Forms 內建控制項的限制，透過工具箱手動匯入 `Windows Media Player` 元件，賦予程式處理複雜視訊與音訊串流的能力。

2. **核心控制介面 (`Ctlcontrols`)**：
   播放器的所有行為皆透過存取 `wmpVideo.Ctlcontrols` 屬性來下達指令。專案中實作了 `play()`、`pause()` 與 `stop()` 方法，實現精準的媒體控制。

3. **`uiMode` 強制覆寫實戰經驗**：
   Windows Media Player 元件的 `uiMode` 屬性若設為 `none` 可隱藏控制列。但由於 COM 元件在執行階段有時會忽略設計工具的設定，本專案於 `Form1` 建構函式中（`InitializeComponent();` 之後）加入 `wmpVideo.uiMode = "none";` 進行強制覆寫，確保介面呈現符合預期。

4. **安全載入機制**：
   在指定 `wmpVideo.URL` 載入新影片後，立刻呼叫 `stop()` 暫止播放。此舉可防止更換檔案時產生突發的爆音或非預期的自動播放。

## 如何執行

1. 使用 Visual Studio 開啟本專案。
2. 按下 `F5` 或點擊 **開始** 按鈕編譯並執行程式。
3. 點擊 **瀏覽** 按鈕，選擇電腦中的 MP4 或 WMV 影片檔。
4. 使用下方的自訂按鈕來控制影片的播放、暫停與停止。
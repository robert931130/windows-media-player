using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace windows_media_player
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            wmpVideo.uiMode = "none";
        }

        // 1. 瀏覽影片按鈕
        private void btnBrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            // 設定可以開啟的影片與聲音格式 
            ofd.Filter = "WMV files (*.wmv)|*.wmv|MP4 files(*.mp4)|*.mp4|AVI files(*.avi)|*.avi|All files (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                wmpVideo.URL = ofd.FileName;  // 將選取的檔案路徑交給播放器
                wmpVideo.Ctlcontrols.stop();  // 載入後先停止，不要讓它自動爆音播放
            }
        }

        // 2. 播放按鈕 
        private void btnPlay_Click(object sender, EventArgs e)
        {
            // 防呆：確認有檔案才播放
            if (!string.IsNullOrWhiteSpace(wmpVideo.URL))
            {
                wmpVideo.Ctlcontrols.play(); // 播放 
            }
        }

        // 3. 暫停按鈕 
        private void btnPause_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.pause(); // 暫停 
        }

        // 4. 停止按鈕 
        private void btnStop_Click(object sender, EventArgs e)
        {
            wmpVideo.Ctlcontrols.stop(); // 停止
        }
    }
}

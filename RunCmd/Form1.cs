using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Configuration;
using System.Net;
using System.Security.Policy;

namespace RunCmd
{
    public partial class FmMain : Form
    {
        public FmMain()
        {
            InitializeComponent();
        }

        private void tsbtnRun_Click(object sender, EventArgs e)
        {
            bgwRunCmd.RunWorkerAsync();
            //
            tsbtnRun.Enabled = false;
            btnRun.Enabled = false;
            tsbtnStop.Enabled = true;
        }

        private void bgwRunCmd_DoWork(object sender, DoWorkEventArgs e)
        {
            int triggerMin = 10;
            int.TryParse(ConfigurationSettings.AppSettings.Get("triggerMin"), out triggerMin);
            int timeoutSec = 60;
            int.TryParse(ConfigurationSettings.AppSettings.Get("timeoutSec"), out timeoutSec);
            String url = "http://localhost:23432/ping.vpy";
            //
            while (true)
            {
                // send http post to vortex service
                try
                {
                    var request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    request.Timeout = timeoutSec * 1000;
                    request.ReadWriteTimeout = timeoutSec * 1000;
                    using (var response = (HttpWebResponse)request.GetResponse())
                    using (var stream = new StreamReader(response.GetResponseStream()))
                    {
                        string result = stream.ReadToEnd();
                        //Console.WriteLine(result);
                    }
                }catch(Exception ex)
                {
                    //Console.WriteLine(ex.Message);
                }
                //
                Thread.Sleep(1000 * 60 * triggerMin);
            }
        }
        

        private void tsbtnStop_Click(object sender, EventArgs e)
        {
            bgwRunCmd.CancelAsync();
            //
            tsbtnRun.Enabled = true;
            btnRun.Enabled = true;
            tsbtnStop.Enabled = false;
        }

        private void FmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            //niMain.Dispose();
            //bgwRunCmd.Dispose();
        }

        private void FmMain_Load(object sender, EventArgs e)
        {
            tsbtnStop.Enabled = false;
            niMain.Visible = true;
            if(ConfigurationSettings.AppSettings.Get("autoRun").ToUpper().Trim() == "Y")
            {
                btnRun_Click(sender, e);
            }
        }

        private void FmMain_MinimumSizeChanged(object sender, EventArgs e)
        {
            
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020;
            if (m.Msg == WM_SYSCOMMAND && (int)m.WParam == SC_MINIMIZE)
            {
                Hide(); // 隐藏窗口而不是最小化
                niMain.ShowBalloonTip(1000, "标题", "这是应用程序的托盘提示", ToolTipIcon.Info); // 可选：显示托盘提示
                return; // 阻止默认的最小化行为
            }
            base.WndProc(ref m);
        }

        private void tsmiDisplay_Click(object sender, EventArgs e)
        {

        }

        private void niMain_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Show(); // 显示窗口
            WindowState = FormWindowState.Normal; // 确保窗口不是最小化的
            this.Activate(); // 将窗口置于前台
        }

        private void tsbtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("该工具用于定时运行Vortex，以使其保持登录Dotmatics系统");
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            tsbtnRun_Click(sender, e);
            if (ConfigurationSettings.AppSettings.Get("autoHide").ToUpper().Trim() == "Y")
            {
                this.WindowState = FormWindowState.Minimized;
                this.ShowInTaskbar = false;
            }
        }
    }
}

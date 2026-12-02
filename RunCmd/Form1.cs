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
            if (bgwRunCmd.IsBusy)
            {
                MessageBox.Show("命令正在执行中，请稍候");
                return;
            }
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
            //
            String url = "http://localhost:23432/ping.vpy";
            string exePath = @"C:\Program Files\Dotmatics\Vortex\runtime\bin\javaw.exe";
            string vortexStartPath = @"C:\Program Files\Dotmatics\Vortex\Vortex.exe";
            //
            //string vortexAutoLoginDotmaticsAppPath = @"C:\ProgramFiles\Dotmatics\Vortex\VortexAutoLoginDotmatics.exe";
            string vortexAutoLoginDotmaticsAppPath = ConfigurationSettings.AppSettings.Get("vortexAutoLoginDotmaticsAppPath");
            if(null == vortexAutoLoginDotmaticsAppPath || vortexAutoLoginDotmaticsAppPath == "")
            {
                vortexAutoLoginDotmaticsAppPath = Application.StartupPath + "\\VortexAutoLoginDotmatics.exe";
            }
            //
            string autoRunVortex = ConfigurationSettings.AppSettings.Get("autoRunVortex");
            //
            string autoLoginDotmatics = ConfigurationSettings.AppSettings.Get("autoLoginDotmatics");
            //
            bool vortexWSOpened = false;
            string autoOpenVortexWS = ConfigurationSettings.AppSettings.Get("autoOpenVortexWS");
            //
            while (true)
            {
                // DoWork 中轮询：
                if (bgwRunCmd.CancellationPending) { e.Cancel = true; return; }
                //如果没有vortex在运行，则不处理，避免打开vortex后，有很多待登录的操作
                if (IsRunning(exePath)) {
                    #region not first run the app
                    // send http post to vortex service
                    try
                    {
                        //
                        var request = (HttpWebRequest)WebRequest.Create(url);
                        request.Method = "GET";
                        if (timeoutSec > 0) { 
                            request.Timeout = timeoutSec * 1000;
                            request.ReadWriteTimeout = timeoutSec * 1000;
                        }
                        else
                        {
                            request.Timeout = Timeout.Infinite;// -1,无限等待响应头
                            request.ReadWriteTimeout = Timeout.Infinite;// -1,无限等待读取响应体 
                        }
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
                    #endregion
                }
                else
                {
                    #region first run app, open vortex and login
                    if (autoRunVortex.ToUpper().Trim() == "Y")
                    {
                        try { 
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = vortexStartPath,
                                WorkingDirectory = Path.GetDirectoryName(vortexStartPath),
                                UseShellExecute = true
                            });
                            if(autoLoginDotmatics.ToUpper().Trim() == "Y")
                            {
                                int vortexOpenLoginSec = 1;
                                int.TryParse(ConfigurationSettings.AppSettings.Get("vortexOpenLoginSec"), out vortexOpenLoginSec);
                                Thread.Sleep(1000 * vortexOpenLoginSec);
                                //
                                Process.Start(new ProcessStartInfo
                                {
                                    FileName = vortexAutoLoginDotmaticsAppPath,
                                    WorkingDirectory = Path.GetDirectoryName(vortexAutoLoginDotmaticsAppPath),
                                    UseShellExecute = true
                                });
                                int vortexOpenWSSec = 1;
                                int.TryParse(ConfigurationSettings.AppSettings.Get("vortexOpenWSSec"), out vortexOpenWSSec);
                                Thread.Sleep(1000 * vortexOpenWSSec);
                            }
                        }
                        catch(Exception ex)
                        {

                        }
                    }
                    #endregion
                }
                //only need run once, but need run after vortex login
                if ("Y" == autoOpenVortexWS && !vortexWSOpened)
                {
                    vortexWSOpened = true;
                    tsbtnDownloadOpenVortexWS_Click(null, null);
                }
                //
                Thread.Sleep(1000 * 60 * triggerMin);
            }
        }

        static bool IsRunning(string exePath)
        {
            string target = Path.GetFullPath(exePath);
            Process[] processes = Process.GetProcessesByName("javaw");
            try
            {
                foreach (Process p in processes)
                {
                    try
                    {
                        // 获取进程的实际可执行文件路径
                        string processPath = p.MainModule.FileName;
                        if (string.Equals(processPath, target, StringComparison.OrdinalIgnoreCase)) { 
                            return true;
                        }
                    }
                    catch (Win32Exception)
                    {
                        // 权限不足或位数不匹配时忽略该进程
                    }
                    catch (InvalidOperationException)
                    {
                        // 进程在读取期间已退出
                    }
                }
                return false;
            }
            finally
            {
                foreach (Process p in processes)
                {
                    p.Dispose();
                }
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
            bgwRunCmd.WorkerSupportsCancellation = true;  // 初始化时设置
            if (ConfigurationSettings.AppSettings.Get("autoRun").ToUpper().Trim() == "Y")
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
            niMain_MouseDoubleClick(null, null);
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
            //if (bgwRunCmd.IsBusy) return;
            if (ConfigurationSettings.AppSettings.Get("autoHide").ToUpper().Trim() == "Y")
            {
                this.WindowState = FormWindowState.Minimized;
                this.ShowInTaskbar = false;
            }
        }

        private void bgwRunCmd_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //MessageBox.Show("task stop.");
        }

        private void tsbtnRunVortex_Click(object sender, EventArgs e)
        {
            string exePath = @"C:\Program Files\Dotmatics\Vortex\runtime\bin\javaw.exe";
            string vortexStartPath = @"C:\Program Files\Dotmatics\Vortex\Vortex.exe";
            if (IsRunning(exePath))
            {
                MessageBox.Show("Vortex已在运行");
                return;
            }
            Process.Start(new ProcessStartInfo
            {
                FileName = vortexStartPath,
                WorkingDirectory = Path.GetDirectoryName(vortexStartPath),
                UseShellExecute = true
            });
        }

        private void tsbtnRunAutoLogin_Click(object sender, EventArgs e)
        {
            string exePath = @"C:\Program Files\Dotmatics\Vortex\runtime\bin\javaw.exe";
            if (!IsRunning(exePath))
            {
                DialogResult dialogResult = MessageBox.Show("Vortex并没有运行，要打开Vortex并登录吗","是否运行Vortex",MessageBoxButtons.YesNo);
                if(dialogResult == DialogResult.Yes)
                {
                    tsbtnRunVortex_Click(null, null);
                }
                else
                {
                    return;
                }
            }
            else
            {
                string vortexAutoLoginDotmaticsAppPath = ConfigurationSettings.AppSettings.Get("vortexAutoLoginDotmaticsAppPath");
                if (null == vortexAutoLoginDotmaticsAppPath || vortexAutoLoginDotmaticsAppPath == "")
                {
                    vortexAutoLoginDotmaticsAppPath = Application.StartupPath + "\\VortexAutoLoginDotmatics.exe";
                }
                Process.Start(new ProcessStartInfo
                {
                    FileName = vortexAutoLoginDotmaticsAppPath,
                    WorkingDirectory = Path.GetDirectoryName(vortexAutoLoginDotmaticsAppPath),
                    UseShellExecute = true
                });
            }
        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsbtnDownloadOpenVortexWS_Click(object sender, EventArgs e)
        {
            string openVortexWSAppPath = ConfigurationSettings.AppSettings.Get("openVortexWSAppPath");
            if (null == openVortexWSAppPath || openVortexWSAppPath == "")
            {
                openVortexWSAppPath = Application.StartupPath + "\\openVortexWSAppPath.cmd";
            }
            Process.Start(new ProcessStartInfo
            {
                FileName = openVortexWSAppPath,
                WorkingDirectory = Path.GetDirectoryName(openVortexWSAppPath),
                UseShellExecute = true
            });
        }
    }
}

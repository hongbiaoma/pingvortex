using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace RunCmd
{
    internal static class Program
    {
        private static Mutex _mutex;
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool createdNew;
            _mutex = new Mutex(true, "Local\\PingVortex", out createdNew);
            //Global\ 前缀表示跨所有用户会话，Local\ 表示仅当前会话
            if (!createdNew)
            {
                //MessageBox.Show("程序已经在运行中！");
                // 查找已有进程并激活窗口
                var current = Process.GetCurrentProcess();
                var existing = Process.GetProcessesByName(current.ProcessName).FirstOrDefault(p => p.Id != current.Id);
                if (existing != null)
                {
                    // 调用 Win32 API 激活窗口
                    ShowWindow(existing.MainWindowHandle, 9);  // SW_RESTORE
                    SetForegroundWindow(existing.MainWindowHandle);
                }
                return;
            }
            //
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FmMain());
            // 保持 mutex 引用，防止被 GC 回收
            GC.KeepAlive(_mutex);
        }

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
    }
}

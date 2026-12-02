namespace RunCmd
{
    partial class FmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FmMain));
            this.bgwRunCmd = new System.ComponentModel.BackgroundWorker();
            this.tsMain = new System.Windows.Forms.ToolStrip();
            this.tsbtnRun = new System.Windows.Forms.ToolStripButton();
            this.tsbtnStop = new System.Windows.Forms.ToolStripButton();
            this.tsbtnAbout = new System.Windows.Forms.ToolStripButton();
            this.niMain = new System.Windows.Forms.NotifyIcon(this.components);
            this.niMs = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDisplay = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRun = new System.Windows.Forms.Button();
            this.tsbtnRunVortex = new System.Windows.Forms.ToolStripButton();
            this.tsbtnRunAutoLogin = new System.Windows.Forms.ToolStripButton();
            this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbtnDownloadOpenVortexWS = new System.Windows.Forms.ToolStripButton();
            this.tsMain.SuspendLayout();
            this.niMs.SuspendLayout();
            this.SuspendLayout();
            // 
            // bgwRunCmd
            // 
            this.bgwRunCmd.WorkerSupportsCancellation = true;
            this.bgwRunCmd.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwRunCmd_DoWork);
            this.bgwRunCmd.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgwRunCmd_RunWorkerCompleted);
            // 
            // tsMain
            // 
            this.tsMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnRun,
            this.tsbtnStop,
            this.tsbtnAbout,
            this.tsbtnRunVortex,
            this.tsbtnRunAutoLogin,
            this.tsbtnDownloadOpenVortexWS});
            this.tsMain.Location = new System.Drawing.Point(0, 0);
            this.tsMain.Name = "tsMain";
            this.tsMain.Size = new System.Drawing.Size(934, 27);
            this.tsMain.TabIndex = 2;
            this.tsMain.Text = "toolStrip1";
            // 
            // tsbtnRun
            // 
            this.tsbtnRun.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnRun.Image")));
            this.tsbtnRun.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnRun.Name = "tsbtnRun";
            this.tsbtnRun.Size = new System.Drawing.Size(139, 24);
            this.tsbtnRun.Text = "运行CMD（&R）";
            this.tsbtnRun.Click += new System.EventHandler(this.tsbtnRun_Click);
            // 
            // tsbtnStop
            // 
            this.tsbtnStop.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnStop.Image")));
            this.tsbtnStop.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnStop.Name = "tsbtnStop";
            this.tsbtnStop.Size = new System.Drawing.Size(138, 24);
            this.tsbtnStop.Text = "停止CMD（&S）";
            this.tsbtnStop.Click += new System.EventHandler(this.tsbtnStop_Click);
            // 
            // tsbtnAbout
            // 
            this.tsbtnAbout.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnAbout.Image")));
            this.tsbtnAbout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAbout.Name = "tsbtnAbout";
            this.tsbtnAbout.Size = new System.Drawing.Size(104, 24);
            this.tsbtnAbout.Text = "关于（&A）";
            this.tsbtnAbout.Click += new System.EventHandler(this.tsbtnAbout_Click);
            // 
            // niMain
            // 
            this.niMain.BalloonTipText = "隐藏到托盘区域了";
            this.niMain.BalloonTipTitle = "PingVortex工具";
            this.niMain.ContextMenuStrip = this.niMs;
            this.niMain.Icon = ((System.Drawing.Icon)(resources.GetObject("niMain.Icon")));
            this.niMain.Text = "PingVortex工具";
            this.niMain.Visible = true;
            this.niMain.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.niMain_MouseDoubleClick);
            // 
            // niMs
            // 
            this.niMs.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.niMs.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDisplay,
            this.tsmiExit});
            this.niMs.Name = "niMs";
            this.niMs.Size = new System.Drawing.Size(109, 52);
            // 
            // tsmiDisplay
            // 
            this.tsmiDisplay.Name = "tsmiDisplay";
            this.tsmiDisplay.Size = new System.Drawing.Size(108, 24);
            this.tsmiDisplay.Text = "显示";
            this.tsmiDisplay.Click += new System.EventHandler(this.tsmiDisplay_Click);
            // 
            // btnRun
            // 
            this.btnRun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRun.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRun.Location = new System.Drawing.Point(0, 27);
            this.btnRun.Margin = new System.Windows.Forms.Padding(4);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(934, 173);
            this.btnRun.TabIndex = 3;
            this.btnRun.Text = "点我！！！点击后将隐藏到后台工作";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // tsbtnRunVortex
            // 
            this.tsbtnRunVortex.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnRunVortex.Image")));
            this.tsbtnRunVortex.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnRunVortex.Name = "tsbtnRunVortex";
            this.tsbtnRunVortex.Size = new System.Drawing.Size(112, 24);
            this.tsbtnRunVortex.Text = "打开Vortex";
            this.tsbtnRunVortex.Click += new System.EventHandler(this.tsbtnRunVortex_Click);
            // 
            // tsbtnRunAutoLogin
            // 
            this.tsbtnRunAutoLogin.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnRunAutoLogin.Image")));
            this.tsbtnRunAutoLogin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnRunAutoLogin.Name = "tsbtnRunAutoLogin";
            this.tsbtnRunAutoLogin.Size = new System.Drawing.Size(137, 24);
            this.tsbtnRunAutoLogin.Text = "登录Dotmatics";
            this.tsbtnRunAutoLogin.Click += new System.EventHandler(this.tsbtnRunAutoLogin_Click);
            // 
            // tsmiExit
            // 
            this.tsmiExit.Name = "tsmiExit";
            this.tsmiExit.Size = new System.Drawing.Size(108, 24);
            this.tsmiExit.Text = "关闭";
            this.tsmiExit.Click += new System.EventHandler(this.tsmiExit_Click);
            // 
            // tsbtnDownloadOpenVortexWS
            // 
            this.tsbtnDownloadOpenVortexWS.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnDownloadOpenVortexWS.Image")));
            this.tsbtnDownloadOpenVortexWS.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDownloadOpenVortexWS.Name = "tsbtnDownloadOpenVortexWS";
            this.tsbtnDownloadOpenVortexWS.Size = new System.Drawing.Size(202, 24);
            this.tsbtnDownloadOpenVortexWS.Text = "下载并打开Vortex工作区";
            this.tsbtnDownloadOpenVortexWS.ToolTipText = "从Outlook中下载Vortex的工作区文件，并打开";
            this.tsbtnDownloadOpenVortexWS.Click += new System.EventHandler(this.tsbtnDownloadOpenVortexWS_Click);
            // 
            // FmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(934, 200);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.tsMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FmMain";
            this.Text = "Vortex Ping 工具";
            this.TopMost = true;
            this.MinimumSizeChanged += new System.EventHandler(this.FmMain_MinimumSizeChanged);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FmMain_FormClosing);
            this.Load += new System.EventHandler(this.FmMain_Load);
            this.tsMain.ResumeLayout(false);
            this.tsMain.PerformLayout();
            this.niMs.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.ComponentModel.BackgroundWorker bgwRunCmd;
        private System.Windows.Forms.ToolStrip tsMain;
        private System.Windows.Forms.ToolStripButton tsbtnRun;
        private System.Windows.Forms.ToolStripButton tsbtnStop;
        private System.Windows.Forms.ToolStripButton tsbtnAbout;
        private System.Windows.Forms.NotifyIcon niMain;
        private System.Windows.Forms.ContextMenuStrip niMs;
        private System.Windows.Forms.ToolStripMenuItem tsmiDisplay;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.ToolStripButton tsbtnRunVortex;
        private System.Windows.Forms.ToolStripButton tsbtnRunAutoLogin;
        private System.Windows.Forms.ToolStripMenuItem tsmiExit;
        private System.Windows.Forms.ToolStripButton tsbtnDownloadOpenVortexWS;
    }
}


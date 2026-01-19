namespace Android_Runner
{
    partial class AndroidApp
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AndroidApp));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnInstall = new System.Windows.Forms.ToolStripMenuItem();
            this.selectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRun = new System.Windows.Forms.ToolStripMenuItem();
            this.cboAppList = new System.Windows.Forms.ToolStripComboBox();
            this.btnUninstall = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRefreshWindows = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCapture = new System.Windows.Forms.ToolStripMenuItem();
            this.cboRunningWindows = new System.Windows.Forms.ToolStripComboBox();
            this.timerAutoDetect = new System.Windows.Forms.Timer(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnVolDown = new System.Windows.Forms.Button();
            this.btnVolUp = new System.Windows.Forms.Button();
            this.picMute = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.timerMixer = new System.Windows.Forms.Timer(this.components);
            this.lstMixer = new System.Windows.Forms.ListBox();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMute)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnInstall,
            this.selectToolStripMenuItem,
            this.btnRun,
            this.cboAppList,
            this.btnUninstall,
            this.btnRefreshWindows,
            this.btnCapture,
            this.cboRunningWindows});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(837, 27);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // btnInstall
            // 
            this.btnInstall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnInstall.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnInstall.Image = global::Android_Runner.Properties.Resources.download;
            this.btnInstall.Name = "btnInstall";
            this.btnInstall.Size = new System.Drawing.Size(28, 23);
            this.btnInstall.Text = "Install";
            this.btnInstall.Click += new System.EventHandler(this.btnInstall_Click);
            // 
            // selectToolStripMenuItem
            // 
            this.selectToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.selectToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.selectToolStripMenuItem.Image = global::Android_Runner.Properties.Resources.Refresh;
            this.selectToolStripMenuItem.Margin = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.selectToolStripMenuItem.Name = "selectToolStripMenuItem";
            this.selectToolStripMenuItem.Padding = new System.Windows.Forms.Padding(0);
            this.selectToolStripMenuItem.Size = new System.Drawing.Size(20, 23);
            this.selectToolStripMenuItem.Text = "Refresh";
            this.selectToolStripMenuItem.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnRun.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnRun.Image = global::Android_Runner.Properties.Resources.Run;
            this.btnRun.Name = "btnRun";
            this.btnRun.Padding = new System.Windows.Forms.Padding(0);
            this.btnRun.Size = new System.Drawing.Size(20, 23);
            this.btnRun.Text = "Run";
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // cboAppList
            // 
            this.cboAppList.AutoSize = false;
            this.cboAppList.Margin = new System.Windows.Forms.Padding(5, 0, 1, 0);
            this.cboAppList.Name = "cboAppList";
            this.cboAppList.Size = new System.Drawing.Size(180, 23);
            // 
            // btnUninstall
            // 
            this.btnUninstall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnUninstall.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnUninstall.Image = global::Android_Runner.Properties.Resources.excluir;
            this.btnUninstall.Name = "btnUninstall";
            this.btnUninstall.Size = new System.Drawing.Size(28, 23);
            this.btnUninstall.Text = "toolStripMenuItem1";
            this.btnUninstall.Click += new System.EventHandler(this.btnUninstall_Click);
            // 
            // btnRefreshWindows
            // 
            this.btnRefreshWindows.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnRefreshWindows.Image = global::Android_Runner.Properties.Resources.Refresh;
            this.btnRefreshWindows.Margin = new System.Windows.Forms.Padding(45, 0, 0, 0);
            this.btnRefreshWindows.Name = "btnRefreshWindows";
            this.btnRefreshWindows.Padding = new System.Windows.Forms.Padding(0);
            this.btnRefreshWindows.Size = new System.Drawing.Size(20, 23);
            this.btnRefreshWindows.Text = "Refresh";
            this.btnRefreshWindows.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCapture
            // 
            this.btnCapture.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnCapture.Image = global::Android_Runner.Properties.Resources.Run;
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Padding = new System.Windows.Forms.Padding(0);
            this.btnCapture.Size = new System.Drawing.Size(20, 23);
            this.btnCapture.Text = "Capture";
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // cboRunningWindows
            // 
            this.cboRunningWindows.Margin = new System.Windows.Forms.Padding(5, 0, 1, 0);
            this.cboRunningWindows.Name = "cboRunningWindows";
            this.cboRunningWindows.Size = new System.Drawing.Size(121, 23);
            // 
            // timerAutoDetect
            // 
            this.timerAutoDetect.Tick += new System.EventHandler(this.timerAutoDetect_Tick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnVolDown);
            this.groupBox1.Controls.Add(this.btnVolUp);
            this.groupBox1.Controls.Add(this.picMute);
            this.groupBox1.Location = new System.Drawing.Point(660, 113);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(175, 53);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Volume";
            // 
            // btnVolDown
            // 
            this.btnVolDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnVolDown.Location = new System.Drawing.Point(112, 19);
            this.btnVolDown.Name = "btnVolDown";
            this.btnVolDown.Size = new System.Drawing.Size(50, 25);
            this.btnVolDown.TabIndex = 5;
            this.btnVolDown.Text = "Vol -";
            this.btnVolDown.UseVisualStyleBackColor = false;
            this.btnVolDown.Click += new System.EventHandler(this.btnVolDown_Click);
            // 
            // btnVolUp
            // 
            this.btnVolUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnVolUp.Location = new System.Drawing.Point(56, 19);
            this.btnVolUp.Name = "btnVolUp";
            this.btnVolUp.Size = new System.Drawing.Size(50, 25);
            this.btnVolUp.TabIndex = 4;
            this.btnVolUp.Text = "Vol +";
            this.btnVolUp.UseVisualStyleBackColor = false;
            this.btnVolUp.Click += new System.EventHandler(this.btnVolUp_Click);
            // 
            // picMute
            // 
            this.picMute.Image = global::Android_Runner.Properties.Resources.Audio;
            this.picMute.Location = new System.Drawing.Point(12, 19);
            this.picMute.Name = "picMute";
            this.picMute.Size = new System.Drawing.Size(27, 25);
            this.picMute.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMute.TabIndex = 3;
            this.picMute.TabStop = false;
            this.picMute.Click += new System.EventHandler(this.picMute_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(730, 44);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close App";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // timerMixer
            // 
            this.timerMixer.Tick += new System.EventHandler(this.timerMixer_Tick);
            // 
            // lstMixer
            // 
            this.lstMixer.FormattingEnabled = true;
            this.lstMixer.Location = new System.Drawing.Point(13, 44);
            this.lstMixer.Name = "lstMixer";
            this.lstMixer.Size = new System.Drawing.Size(641, 251);
            this.lstMixer.TabIndex = 5;
            // 
            // AndroidApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(837, 302);
            this.Controls.Add(this.lstMixer);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "AndroidApp";
            this.Text = "Android Runner";
            this.Load += new System.EventHandler(this.AndroidApp_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMute)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnInstall;
        private System.Windows.Forms.ToolStripMenuItem btnRun;
        private System.Windows.Forms.ToolStripMenuItem selectToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox cboAppList;
        private System.Windows.Forms.ToolStripMenuItem btnRefreshWindows;
        private System.Windows.Forms.ToolStripComboBox cboRunningWindows;
        private System.Windows.Forms.ToolStripMenuItem btnCapture;
        private System.Windows.Forms.Timer timerAutoDetect;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox picMute;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnVolDown;
        private System.Windows.Forms.Button btnVolUp;
        private System.Windows.Forms.ToolStripMenuItem btnUninstall;
        private System.Windows.Forms.Timer timerMixer;
        private System.Windows.Forms.ListBox lstMixer;
    }
}


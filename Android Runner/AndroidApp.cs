using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics; // Needed for Process

namespace Android_Runner
{
    public partial class AndroidApp : Form
    {
        private bool _isMuted = false;
        private IntPtr _currentGameHandle = IntPtr.Zero; // For the 'Close' button
        private string _targetWindowHint = "";

        public AndroidApp()
        {
            InitializeComponent();
            picMute.Image = Properties.Resources.Audio;
            picMute.SizeMode = PictureBoxSizeMode.Zoom;
        }

        // --- 1. STARTUP: Open 'Archive' & Load List ---
        private void AndroidApp_Load(object sender, EventArgs e)
        {
            if (Environment.Is64BitProcess)
                this.Text = "Android Runner [MODO x64 - CORRETO]";
            else
                this.Text = "Android Runner [MODO 32-BIT - ERRADO]";

            // A. Wake up WSA (Open 'Files/Archive')
            WsaLauncher.StartWsaEngine();

            // B. Load App List
            ReloadPackageList();

            // C. Start looking for the game window (For Close Button)
            timerAutoDetect.Start();

            // D. Start the Audio Mixer Scanner (For the ListBox) <--- ADD THIS
            timerMixer.Start();
        }

        // BOTÃO AUMENTAR VOLUME
        private void btnVolUp_Click(object sender, EventArgs e)
        {
            // Agora usamos "WsaClient" pois confirmamos que é esse o nome na lista
            float? currentVol = VolumeMixer.GetApplicationVolume("WsaClient");

            if (currentVol.HasValue)
            {
                float newVol = currentVol.Value + 10;
                if (newVol > 100) newVol = 100;
                VolumeMixer.SetApplicationVolume("WsaClient", newVol);
                this.Text = $"Vol: {Math.Round(newVol)}%";
            }
            else
            {
                MessageBox.Show("O jogo precisa estar emitindo som para ser encontrado!");
            }
        }

        // BOTÃO DIMINUIR VOLUME
        private void btnVolDown_Click(object sender, EventArgs e)
        {
            float? currentVol = VolumeMixer.GetApplicationVolume("WsaClient");

            if (currentVol.HasValue)
            {
                float newVol = currentVol.Value - 10;
                if (newVol < 0) newVol = 0;
                VolumeMixer.SetApplicationVolume("WsaClient", newVol);
                this.Text = $"Vol: {Math.Round(newVol)}%";
            }
        }

        // BOTÃO MUTE
        private void picMute_Click(object sender, EventArgs e)
        {
            _isMuted = !_isMuted;
            picMute.Image = _isMuted ? Properties.Resources.Mute : Properties.Resources.Audio;

            // Se mutar, joga volume para 0. Se desmutar, volta para 50 (ou o valor que preferir)
            VolumeMixer.SetApplicationVolume("WsaClient", _isMuted ? 0 : 50);
        }

        // --- 3. RUN GAME ---
        private void btnRun_Click(object sender, EventArgs e)
        {
            if (cboAppList.SelectedItem == null) return;

            string package = cboAppList.SelectedItem.ToString();
            // Hint: "com.game.ninja" -> "ninja"
            _targetWindowHint = package.Substring(package.LastIndexOf('.') + 1);

            btnRun.Enabled = false;
            btnRun.Text = "Launching...";

            Task.Run(() =>
            {
                WsaLauncher.LaunchApp(package);
                this.Invoke(new Action(() => {
                    btnRun.Enabled = true;
                    btnRun.Text = "Run App";
                }));
            });
        }

        // --- 4. AUTO-DETECT (For Close Button) ---
        private void timerAutoDetect_Tick(object sender, EventArgs e)
        {
            var allWindows = WsaLauncher.GetAllWindows();

            // Keep the dropdown fresh
            string currentSelection = cboRunningWindows.SelectedItem?.ToString();
            cboRunningWindows.Items.Clear();
            bool foundTarget = false;

            foreach (var win in allWindows)
            {
                // Filter out system junk
                if (win.Title != "Program Manager" && win.Title != "Settings" && win.Title != "Microsoft Text Input Application")
                {
                    cboRunningWindows.Items.Add(win.Title);

                    // If this matches our game hint (e.g. "ninja"), grab it!
                    if (!string.IsNullOrEmpty(_targetWindowHint) &&
                        win.Title.IndexOf(_targetWindowHint, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        cboRunningWindows.SelectedItem = win.Title;
                        _currentGameHandle = win.Handle;
                        foundTarget = true;
                    }
                }
            }

            // Restore selection if we didn't find a new target
            if (!foundTarget && currentSelection != null && cboRunningWindows.Items.Contains(currentSelection))
            {
                cboRunningWindows.SelectedItem = currentSelection;
            }
        }

        // --- 5. STANDARD BUTTONS (Close, Install, Refresh) ---
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (_currentGameHandle != IntPtr.Zero)
            {
                WsaLauncher.CloseWindowHandle(_currentGameHandle);
                _currentGameHandle = IntPtr.Zero;
                _targetWindowHint = ""; // Stop searching
                MessageBox.Show("App Closed");
            }
            else
            {
                MessageBox.Show("No app selected to close.");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ReloadPackageList();
        }

        private void ReloadPackageList()
        {
            try
            {
                List<string> apps = WsaLauncher.GetInstalledPackages();
                cboAppList.Items.Clear();
                foreach (string app in apps) cboAppList.Items.Add(app);
                if (cboAppList.Items.Count > 0) cboAppList.SelectedIndex = 0;
            }
            catch { }
        }

        // Keep your Install Logic...
        private void btnInstall_Click(object sender, EventArgs e)
        {
            // (Use the install logic from previous steps)
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "APK Files|*.apk";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                btnInstall.Enabled = false; btnInstall.Text = "Installing...";
                Task.Run(() => {
                    try
                    {
                        WsaLauncher.InstallApk(openFileDialog.FileName);
                        this.Invoke(new Action(() => {
                            MessageBox.Show("Done!"); ReloadPackageList();
                            btnInstall.Enabled = true; btnInstall.Text = "Install APK";
                        }));
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() => MessageBox.Show("Error: " + ex.Message)));
                    }
                });
            }
        }
        private void btnUninstall_Click(object sender, EventArgs e)
        {
            // 1. Validation
            if (cboAppList.SelectedItem == null)
            {
                MessageBox.Show("Please select an app to uninstall.");
                return;
            }

            string package = cboAppList.SelectedItem.ToString();

            // 2. Confirmation (Important!)
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to uninstall:\n{package}?",
                "Confirm Uninstall",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                btnInstall.Enabled = false; // Prevent clicks during process
                btnUninstall.Enabled = false;

                Task.Run(() =>
                {
                    try
                    {
                        // 3. Run Uninstall
                        WsaLauncher.UninstallApp(package);

                        // 4. Refresh UI
                        this.Invoke(new Action(() =>
                        {
                            MessageBox.Show("Uninstall command sent!");
                            ReloadPackageList(); // Remove it from the dropdown

                            btnInstall.Enabled = true;
                            btnUninstall.Enabled = true;
                        }));
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() => MessageBox.Show("Error: " + ex.Message)));
                    }
                });
            }
        }

        // Manual Capture
        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (cboRunningWindows.SelectedItem == null) return;
            string title = cboRunningWindows.SelectedItem.ToString();
            _currentGameHandle = WsaLauncher.FindHandleByTitle(title);
            MessageBox.Show("Targeting: " + title);
        }

        private void timerMixer_Tick(object sender, EventArgs e)
        {
            // 1. Get snapshot
            var sessions = VolumeMixer.GetAllSessions();

            // 2. Save position
            int topIndex = lstMixer.TopIndex;
            int selectedIndex = lstMixer.SelectedIndex;

            lstMixer.Items.Clear();

            // 3. DEBUG: If no sessions found, show a message
            if (sessions.Count == 0)
            {
                lstMixer.Items.Add("Scanning... (No audio found)");
                lstMixer.Items.Add("Try running as Administrator.");
            }
            else
            {
                foreach (var session in sessions)
                {
                    string entry = $"{session.Name}   [ {session.Volume}% ]";
                    lstMixer.Items.Add(entry);
                }
            }

            // Restore view
            if (lstMixer.Items.Count > 0)
            {
                if (topIndex < lstMixer.Items.Count) lstMixer.TopIndex = topIndex;
                if (selectedIndex < lstMixer.Items.Count) lstMixer.SelectedIndex = selectedIndex;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using System.Linq;

public class WsaLauncher
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    private const uint WM_CLOSE = 0x0010;
    private const uint WM_APPCOMMAND = 0x0319;
    private const int APPCOMMAND_VOLUME_MUTE = 0x80000;
    private const int APPCOMMAND_VOLUME_DOWN = 0x90000;
    private const int APPCOMMAND_VOLUME_UP = 0xA0000;
    // --- 1. IMPORTAÇÕES DA API DO WINDOWS ---
    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    static extern bool MoveWindow(IntPtr Handle, int x, int y, int w, int h, bool repaint);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    // APIs para manipular o estilo da janela (remover bordas)
    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    // Constantes para remover bordas e título
    private const int GWL_STYLE = -16;
    private const int WS_CAPTION = 0x00C00000;
    private const int WS_THICKFRAME = 0x00040000;
    private const int WS_SYSMENU = 0x00080000;

    // CONFIGURAÇÃO
    private const string AdbPath = @"C:\Users\mathe\Documents\WSA\platform-tools\adb.exe";

    // ==========================================
    // 2. FUNÇÕES DO SISTEMA "IMÃ" (MAGNET)
    // ==========================================

    // --- STARTUP: Open 'Files' (Archive) to wake up audio ---
    public static void StartWsaEngine()
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "WsaClient.exe",
                // This URI opens the default Android "Files" app
                Arguments = "/launch wsa://com.android.documentsui",
                UseShellExecute = true,
                CreateNoWindow = true
            };
            Process.Start(psi);
        }
        catch
        {
            // Fallback if WsaClient isn't in PATH
        }
    }

    // --- ANDROID-ONLY VOLUME (Does not change Windows Volume) ---
    public static void AndroidVolumeUp()
    {
        RunAdbCommand("connect 127.0.0.1:58526");
        RunAdbCommand("shell input keyevent 24"); // Key 24 = Vol Up
    }

    public static void AndroidVolumeDown()
    {
        RunAdbCommand("connect 127.0.0.1:58526");
        RunAdbCommand("shell input keyevent 25"); // Key 25 = Vol Down
    }

    public static void AndroidMute()
    {
        RunAdbCommand("connect 127.0.0.1:58526");
        RunAdbCommand("shell input keyevent 164"); // Key 164 = Mute Toggle
    }
    // --- UNINSTALL APP ---
    public static void UninstallApp(string packageName)
    {
        // 1. Ensure connection
        RunAdbCommand("connect 127.0.0.1:58526");

        // 2. Send uninstall command
        // (The -k option would keep data, but usually you want a clean remove, so we omit it)
        RunAdbCommand($"uninstall {packageName}");
    }
    // Cola a janela em cima do painel e remove as bordas
    public static void MagnetWindowToPanel(IntPtr appHandle, Panel targetPanel)
    {
        if (appHandle == IntPtr.Zero) return;

        // A. Remove as bordas para parecer "dentro" do form
        int style = GetWindowLong(appHandle, GWL_STYLE);
        style = style & ~WS_CAPTION & ~WS_THICKFRAME & ~WS_SYSMENU;
        SetWindowLong(appHandle, GWL_STYLE, style);

        // B. Calcula onde o painel está na tela real
        System.Drawing.Point screenPos = targetPanel.PointToScreen(System.Drawing.Point.Empty);

        // C. Move a janela do jogo para cobrir o painel
        MoveWindow(appHandle, screenPos.X, screenPos.Y, targetPanel.Width, targetPanel.Height, true);
    }
    // A. CLOSE THE APP (Sends Alt+F4 signal)
    public static void CloseWindowHandle(IntPtr appHandle)
    {
        if (appHandle != IntPtr.Zero)
        {
            SendMessage(appHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }
    }

    public static void SendMediaCommand(IntPtr handle, string command)
    {
        if (handle == IntPtr.Zero) return;

        int cmd = 0;
        switch (command)
        {
            case "MUTE": cmd = APPCOMMAND_VOLUME_MUTE; break;
            case "DOWN": cmd = APPCOMMAND_VOLUME_DOWN; break;
            case "UP": cmd = APPCOMMAND_VOLUME_UP; break;
        }

        if (cmd != 0)
        {
            // This sends the command "from" the window, forcing Windows to react
            SendMessage(handle, WM_APPCOMMAND, handle, (IntPtr)cmd);
        }
    }
    public static IntPtr FindHandleByTitle(string exactTitle)
    {
        return FindWindow(null, exactTitle);
    }

    // ==========================================
    // 3. FUNÇÕES DE INSTALAÇÃO E LISTAGEM (ADB)
    // ==========================================

    // Add this to WsaLauncher.cs
    public static void LaunchApp(string packageName)
    {
        RunAdbCommand("connect 127.0.0.1:58526");
        RunAdbCommand($"shell monkey -p {packageName} -c android.intent.category.LAUNCHER 1");
    }
    // Lista os pacotes instalados (ex: com.jogo.ninja)
    public static List<string> GetInstalledPackages()
    {
        List<string> packages = new List<string>();

        // 1. Garante a conexão antes de listar
        RunAdbCommand("connect 127.0.0.1:58526");

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = AdbPath,
            Arguments = "shell pm list packages -3",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            // Removi a linha do Encoding daqui
        };

        try
        {
            using (Process p = new Process())
            {
                p.StartInfo = psi;
                // A FORMA CORRETA NO .NET FRAMEWORK:
                p.StartInfo.StandardOutputEncoding = Encoding.UTF8;

                p.Start();

                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit(5000);

                using (StringReader reader = new StringReader(output))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.StartsWith("package:"))
                        {
                            packages.Add(line.Replace("package:", "").Trim());
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine("Erro ADB: " + ex.Message);
        }

        return packages;
    }

    // Instala um APK
    public static void InstallApk(string apkPath)
    {
        if (!File.Exists(apkPath)) { MessageBox.Show("Arquivo não encontrado"); return; }
        RunAdbCommand("connect 127.0.0.1:58526");
        RunAdbCommand($"install -r \"{apkPath}\"");
    }

    // ==========================================
    // 4. FUNÇÕES DE LANÇAMENTO INTELIGENTE
    // ==========================================

    // Lança, espera abrir e depois "Imanta" (Magnet)
    public static void SmartLaunchAndEmbed(string packageName, string titleHint, Panel targetPanel)
    {
        // 1. Lança o app via ADB
        RunAdbCommand("connect 127.0.0.1:58526");
        RunAdbCommand($"shell monkey -p {packageName} -c android.intent.category.LAUNCHER 1");

        // 2. Espera a janela aparecer
        IntPtr foundHandle = IntPtr.Zero;
        int attempts = 0;

        while (foundHandle == IntPtr.Zero && attempts < 40) // Espera até 20 segundos
        {
            Thread.Sleep(500);
            var allWindows = GetAllWindows();

            // Procura uma janela que contenha a dica (ex: "Ninja")
            var match = allWindows.FirstOrDefault(w =>
                w.Title.IndexOf(titleHint, StringComparison.OrdinalIgnoreCase) >= 0);

            if (match.Handle != IntPtr.Zero) foundHandle = match.Handle;
            attempts++;
        }

        if (foundHandle == IntPtr.Zero)
        {
            MessageBox.Show($"O jogo iniciou, mas não achei a janela '{titleHint}'. Verifique o nome!");
            return;
        }

        // 3. Aplica o Imã (Remove bordas e cola no painel)
        MagnetWindowToPanel(foundHandle, targetPanel);
    }

    // ==========================================
    // 5. HELPER: LISTAR TODAS AS JANELAS
    // ==========================================
    public struct WindowInfo { public IntPtr Handle; public string Title; }

    public static List<WindowInfo> GetAllWindows()
    {
        List<WindowInfo> windows = new List<WindowInfo>();
        EnumWindows((hWnd, lParam) =>
        {
            if (IsWindowVisible(hWnd))
            {
                StringBuilder sb = new StringBuilder(256);
                GetWindowText(hWnd, sb, 256);
                string title = sb.ToString();
                if (!string.IsNullOrWhiteSpace(title) && title != "Program Manager")
                    windows.Add(new WindowInfo { Handle = hWnd, Title = title });
            }
            return true;
        }, IntPtr.Zero);
        return windows.OrderBy(w => w.Title).ToList();
    }

    // Helper interno para comandos ADB
    private static void RunAdbCommand(string args)
    {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = AdbPath,
            Arguments = args,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using (Process p = Process.Start(psi))
        {
            if (!p.WaitForExit(5000)) // Espera no máximo 5 segundos
            {
                p.Kill();
            }
        }
    }
}
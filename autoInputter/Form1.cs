using System;
using System.Drawing; // UI の位置・サイズ関連
using System.Runtime.InteropServices; // Win32 API 呼び出し (P/Invoke)
using System.Threading; // Thread.Sleep / Monitor
using System.Windows.Forms; // Windows Forms

namespace autoInputter
{
    // Designer 側と合わせる partial クラス。Form1.Designer.cs が他半分を持っています。
    public partial class Form1 : Form
    {
        // Win32 API: マウス操作（シンプル実装）
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

        // カーソル移動用 API
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetCursorPos(int X, int Y);

        // mouse_event のフラグ（左クリック）
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;

        // 重複実行防止用ロック
        private readonly object _actionLock = new();

        public Form1()
        {
            InitializeComponent(); // Designer が生成した初期化
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // フォームロード時に行う処理があれば追加
            // Designer で配置したコントロールはここで初期値を設定できます。
            if (_numInterval != null)
            {
                _numInterval.Value = 100; // デフォルトを 100ms に設定
            }
            if (_numX != null) _numX.Value = Cursor.Position.X;
            if (_numY != null) _numY.Value = Cursor.Position.Y;
            if (_modeCombo != null && _modeCombo.Items.Count > 0) _modeCombo.SelectedIndex = 0;
        }

        // Run Once ボタンから呼ばれる: 一度だけ実行
        private void BtnRunOnce_Click(object? sender, EventArgs e)
        {
            ExecuteActionOnce();
        }

        // 実際のアクション実行 (マウス or キーボード)
        private void ExecuteActionOnce()
        {
            // モードが未選択の場合の安全対策
            if (_modeCombo == null) return;

            if (_modeCombo.SelectedIndex == 0)
            {
                // マウスクリックモード
                if (_chkMoveCursor != null && _chkMoveCursor.Checked)
                {
                    int x = (int)_numX.Value;
                    int y = (int)_numY.Value;
                    SetCursorPos(x, y); // カーソル移動
                    Thread.Sleep(10); // 移動が反映されるのを少し待つ
                }
                // 左クリック送信
                mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
            }
            else
            {
                // キーボードマクロモード
                string macro = _txtMacro?.Text ?? string.Empty;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => RunMacro(macro)));
                }
                else
                {
                    RunMacro(macro);
                }
            }
        }

        // 簡易マクロ実行: ';' 区切りでトークンを処理
        // {DELAY N} をサポート。それ以外は SendKeys へ渡す（特殊キーは {ENTER} 等）。
        private void RunMacro(string macro)
        {
            if (string.IsNullOrWhiteSpace(macro)) return;
            string[] tokens = macro.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var raw in tokens)
            {
                string token = raw.Trim();
                if (token.Length == 0) continue;
                if (token.StartsWith("{DELAY", StringComparison.OrdinalIgnoreCase) && token.EndsWith("}"))
                {
                    string inner = token.Substring(6, token.Length - 7).Trim();
                    if (int.TryParse(inner, out int ms) && ms > 0)
                    {
                        Thread.Sleep(ms);
                    }
                    continue;
                }

                try
                {
                    // SendKeys はアクティブウィンドウにキーを送る。対象がフォーカスを持っていることを確認すること。
                    SendKeys.SendWait(token);
                    Thread.Sleep(10);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("RunMacro error: " + ex.Message);
                }
            }
        }
    }
}

namespace autoInputter
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // Designerで配置するコントロールの生成とプロパティ設定を行います。
            // このメソッドはVisual Studioのフォームデザイナによって読み込まれ、
            // デザイン時にコントロールが正しく表示・編集できるようになります。
            components = new System.ComponentModel.Container();

            // 操作モード選択のコンボボックスを生成します。
            // "Mouse Click" と "Keyboard Macro" の2つのモードを持ちます。
            _modeCombo = new ComboBox();
            // タイマー間隔（ミリ秒）を指定する NumericUpDown。
            // 実行間隔をユーザーが設定できるようにするためのコントロールです。
            _numInterval = new NumericUpDown();
            // 間隔の単位を示すラベル（ms）
            _lblInterval = new Label();
            // クリック前にカーソルを移動するかを指定するチェックボックス
            _chkMoveCursor = new CheckBox();
            // カーソルのX座標を指定する NumericUpDown
            _numX = new NumericUpDown();
            // カーソルのY座標を指定する NumericUpDown
            _numY = new NumericUpDown();
            // X,Y 表示ラベル
            _lblXY = new Label();
            // マクロ入力欄（複数行）。セミコロン区切りでコマンドを記述します。
            _txtMacro = new TextBox();
            // 1回だけ実行するためのボタン（Run Once）
            _btnRunOnce = new Button();
            // テスト用の何もしないダミーのテキストボックス（読み取り専用）
            _txtDummy = new TextBox();

            ((System.ComponentModel.ISupportInitialize)_numInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numY).BeginInit();
            SuspendLayout();

            // 
            // _modeCombo
            // 
            // ※ デザイン時に表示される操作選択部分です。
            _modeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _modeCombo.FormattingEnabled = true;
            _modeCombo.Items.AddRange(new object[] { "Mouse Click", "Keyboard Macro" });
            _modeCombo.Location = new Point(10, 10);
            _modeCombo.Name = "_modeCombo";
            _modeCombo.Size = new Size(260, 23);
            _modeCombo.TabIndex = 1;

            // 
            // _numInterval
            // 
            // 実行間隔(ms)を設定するコントロール。最小10ms、最大100000ms。
            _numInterval.Location = new Point(10, 39);
            _numInterval.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            _numInterval.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            _numInterval.Name = "_numInterval";
            _numInterval.Size = new Size(120, 23);
            _numInterval.TabIndex = 2;
            _numInterval.Value = new decimal(new int[] { 10, 0, 0, 0 });

            // 
            // _lblInterval
            // 
            // 単位ラベル（ms）: ユーザーに間隔の単位を分かりやすく示します。
            _lblInterval.AutoSize = true;
            _lblInterval.Location = new Point(136, 42);
            _lblInterval.Name = "_lblInterval";
            _lblInterval.Size = new Size(23, 15);
            _lblInterval.TabIndex = 3;
            _lblInterval.Text = "ms";

            // 
            // _chkMoveCursor
            // 
            // クリック前にカーソルを指定座標へ移動するかどうかを指定します。
            _chkMoveCursor.AutoSize = true;
            _chkMoveCursor.Location = new Point(10, 70);
            _chkMoveCursor.Name = "_chkMoveCursor";
            _chkMoveCursor.Size = new Size(156, 19);
            _chkMoveCursor.TabIndex = 4;
            _chkMoveCursor.Text = "Move cursor before click";
            _chkMoveCursor.UseVisualStyleBackColor = true;

            // 
            // _numX
            // 
            // カーソルX座標入力欄。スクリーン座標をピクセル単位で指定します。
            _numX.Location = new Point(10, 95);
            _numX.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _numX.Name = "_numX";
            _numX.Size = new Size(70, 23);
            _numX.TabIndex = 5;

            // 
            // _numY
            // 
            // カーソルY座標入力欄。スクリーン座標をピクセル単位で指定します。
            _numY.Location = new Point(86, 95);
            _numY.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _numY.Name = "_numY";
            _numY.Size = new Size(70, 23);
            _numY.TabIndex = 6;

            // 
            // _lblXY
            // 
            _lblXY.AutoSize = true;
            _lblXY.Location = new Point(162, 98);
            _lblXY.Name = "_lblXY";
            _lblXY.Size = new Size(27, 15);
            _lblXY.TabIndex = 7;
            _lblXY.Text = "X, Y";

            // 
            // _txtMacro
            // 
            // マクロ入力欄: セミコロン (;) 区切りでコマンドを並べます。
            // 例: "Hello;{ENTER};{DELAY 200};{TAB};World"
            _txtMacro.Location = new Point(10, 121);
            _txtMacro.Multiline = true;
            _txtMacro.Name = "_txtMacro";
            _txtMacro.ScrollBars = ScrollBars.Vertical;
            _txtMacro.Size = new Size(260, 80);
            _txtMacro.TabIndex = 8;
            _txtMacro.Text = "Hello;{ENTER};{DELAY 200};{TAB};World";

            // 
            // _btnRunOnce
            // 
            // ひとつだけ実行するテスト用ボタン。
            _btnRunOnce.Location = new Point(10, 207);
            _btnRunOnce.Name = "_btnRunOnce";
            _btnRunOnce.Size = new Size(120, 23);
            _btnRunOnce.TabIndex = 9;
            _btnRunOnce.Text = "Run Once";
            _btnRunOnce.UseVisualStyleBackColor = true;
            _btnRunOnce.Click += BtnRunOnce_Click;

            // 
            // _txtDummy (test, does nothing)
            // 
            // テスト用の読み取り専用テキストボックスを右隣に配置します。
            // デザイン時に見えるだけでプログラム上の処理は行いません。
            _txtDummy.Location = new Point(280, 121);
            _txtDummy.Multiline = true;
            _txtDummy.Name = "_txtDummy";
            _txtDummy.ReadOnly = true; // テスト用で編集不可にする
            _txtDummy.ScrollBars = ScrollBars.Vertical;
            _txtDummy.Size = new Size(200, 80);
            _txtDummy.TabIndex = 10;
            _txtDummy.Text = "";

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 305);
            // コントロールをフォームに追加します。
            Controls.Add(_modeCombo);
            Controls.Add(_numInterval);
            Controls.Add(_lblInterval);
            Controls.Add(_chkMoveCursor);
            Controls.Add(_numX);
            Controls.Add(_numY);
            Controls.Add(_lblXY);
            Controls.Add(_txtMacro);
            Controls.Add(_btnRunOnce);
            Controls.Add(_txtDummy);
            Name = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)_numInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numX).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numY).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        // 以下はDesignerで定義されたコントロールのフィールドです。
        // デザイナで追加/削除するとここが更新されます。
        private System.Windows.Forms.ComboBox _modeCombo;
        private System.Windows.Forms.NumericUpDown _numInterval;
        private System.Windows.Forms.Label _lblInterval;
        private System.Windows.Forms.CheckBox _chkMoveCursor;
        private System.Windows.Forms.NumericUpDown _numX;
        private System.Windows.Forms.NumericUpDown _numY;
        private System.Windows.Forms.Label _lblXY;
        private System.Windows.Forms.TextBox _txtMacro;
        private System.Windows.Forms.Button _btnRunOnce;
        private System.Windows.Forms.TextBox _txtDummy;
    }
}

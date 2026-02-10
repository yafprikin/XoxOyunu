namespace XoxGame;

partial class Form1 {
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

   
    private void InitializeComponent() {
        tableLayoutPanel1 = new TableLayoutPanel();
        comboMode = new ComboBox();
        labelMode = new Label();
        comboDifficulty = new ComboBox();
        labelDifficulty = new Label();
        btnStart = new Button();
        btnReset = new Button();
        lblStatus = new Label();
        lblTimer = new Label();
        comboRole = new ComboBox();
        labelRole = new Label();
        txtIp = new TextBox();
        txtPort = new TextBox();
        labelIp = new Label();
        labelPort = new Label();
        SuspendLayout();
      
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tableLayoutPanel1.Location = new Point(12, 12);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 3;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
        tableLayoutPanel1.Size = new Size(360, 360);
        tableLayoutPanel1.TabIndex = 0;

        comboMode.DropDownStyle = ComboBoxStyle.DropDownList;
        comboMode.FormattingEnabled = true;
        comboMode.Items.AddRange(new object[] { "Aynı PC", "Bilgisayara Karşı", "Ağ Üzerinden" });
        comboMode.Location = new Point(430, 40);
        comboMode.Name = "comboMode";
        comboMode.Size = new Size(180, 23);
        comboMode.TabIndex = 1;
        comboMode.SelectedIndexChanged += comboMode_SelectedIndexChanged;

        labelMode.AutoSize = true;
        labelMode.Location = new Point(430, 20);
        labelMode.Name = "labelMode";
        labelMode.Size = new Size(93, 15);
        labelMode.TabIndex = 2;
        labelMode.Text = "Oyun Modu Seç";

        comboDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
        comboDifficulty.FormattingEnabled = true;
        comboDifficulty.Items.AddRange(new object[] { "Kolay", "Zor" });
        comboDifficulty.Location = new Point(430, 95);
        comboDifficulty.Name = "comboDifficulty";
        comboDifficulty.Size = new Size(180, 23);
        comboDifficulty.TabIndex = 3;

        labelDifficulty.AutoSize = true;
        labelDifficulty.Location = new Point(430, 75);
        labelDifficulty.Name = "labelDifficulty";
        labelDifficulty.Size = new Size(75, 15);
        labelDifficulty.TabIndex = 4;
        labelDifficulty.Text = "Zorluk Seviyesi";

        btnStart.Location = new Point(430, 280);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(180, 30);
        btnStart.TabIndex = 5;
        btnStart.Text = "Oyunu Başlat/Bağlan";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;

        btnReset.Location = new Point(430, 320);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(180, 30);
        btnReset.TabIndex = 6;
        btnReset.Text = "Yeni Oyun";
        btnReset.UseVisualStyleBackColor = true;
        btnReset.Click += btnReset_Click;

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 385);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(110, 15);
        lblStatus.TabIndex = 7;
        lblStatus.Text = "Durum: Hazır bekle";

        lblTimer.AutoSize = true;
        lblTimer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblTimer.Location = new Point(430, 365);
        lblTimer.Name = "lblTimer";
        lblTimer.Size = new Size(75, 21);
        lblTimer.TabIndex = 8;
        lblTimer.Text = "Süre: 10s";

        comboRole.DropDownStyle = ComboBoxStyle.DropDownList;
        comboRole.FormattingEnabled = true;
        comboRole.Items.AddRange(new object[] { "Sunucu", "İstemci" });
        comboRole.Location = new Point(430, 150);
        comboRole.Name = "comboRole";
        comboRole.Size = new Size(180, 23);
        comboRole.TabIndex = 9;

        labelRole.AutoSize = true;
        labelRole.Location = new Point(430, 130);
        labelRole.Name = "labelRole";
        labelRole.Size = new Size(75, 15);
        labelRole.TabIndex = 10;
        labelRole.Text = "Ağ Rolü (Host)";

        txtIp.Location = new Point(430, 205);
        txtIp.Name = "txtIp";
        txtIp.PlaceholderText = "127.0.0.1";
        txtIp.Size = new Size(180, 23);
        txtIp.TabIndex = 11;

        txtPort.Location = new Point(430, 245);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(180, 23);
        txtPort.TabIndex = 12;
        txtPort.Text = "5000";

        labelIp.AutoSize = true;
        labelIp.Location = new Point(430, 185);
        labelIp.Name = "labelIp";
        labelIp.Size = new Size(95, 15);
        labelIp.TabIndex = 13;
        labelIp.Text = "Sunucu IP Adresi";

        labelPort.AutoSize = true;
        labelPort.Location = new Point(430, 225);
        labelPort.Name = "labelPort";
        labelPort.Size = new Size(61, 15);
        labelPort.TabIndex = 14;
        labelPort.Text = "Port (örn 5000)";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 420);
        Controls.Add(labelPort);
        Controls.Add(labelIp);
        Controls.Add(txtPort);
        Controls.Add(txtIp);
        Controls.Add(labelRole);
        Controls.Add(comboRole);
        Controls.Add(lblTimer);
        Controls.Add(lblStatus);
        Controls.Add(btnReset);
        Controls.Add(btnStart);
        Controls.Add(labelDifficulty);
        Controls.Add(comboDifficulty);
        Controls.Add(labelMode);
        Controls.Add(comboMode);
        Controls.Add(tableLayoutPanel1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        Text = "XOX - Socketlı";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tableLayoutPanel1;
    private ComboBox comboMode;
    private Label labelMode;
    private ComboBox comboDifficulty;
    private Label labelDifficulty;
    private Button btnStart;
    private Button btnReset;
    private Label lblStatus;
    private Label lblTimer;
    private ComboBox comboRole;
    private Label labelRole;
    private TextBox txtIp;
    private TextBox txtPort;
    private Label labelIp;
    private Label labelPort;
}

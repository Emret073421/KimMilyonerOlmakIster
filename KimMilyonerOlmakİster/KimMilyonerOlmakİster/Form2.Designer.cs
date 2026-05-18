namespace KimMilyonerOlmakİster
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            sayackutusu = new TextBox();
            D = new Button();
            C = new Button();
            B = new Button();
            A = new Button();
            sorukutusu = new TextBox();
            Seyirci = new Button();
            Yarı = new Button();
            telefon = new Button();
            logo = new Panel();
            panel2 = new Panel();
            btn1000000 = new Button();
            btn500000 = new Button();
            btn250000 = new Button();
            btn125000 = new Button();
            btn64000 = new Button();
            btn32000 = new Button();
            btn16000 = new Button();
            btn8000 = new Button();
            btn4000 = new Button();
            btn2000 = new Button();
            btn1000 = new Button();
            btn500 = new Button();
            Sayac = new System.Windows.Forms.Timer(components);
            soru = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(sayackutusu);
            panel1.Controls.Add(D);
            panel1.Controls.Add(C);
            panel1.Controls.Add(B);
            panel1.Controls.Add(A);
            panel1.Controls.Add(sorukutusu);
            panel1.Controls.Add(Seyirci);
            panel1.Controls.Add(Yarı);
            panel1.Controls.Add(telefon);
            panel1.Controls.Add(logo);
            panel1.Location = new Point(27, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(750, 500);
            panel1.TabIndex = 0;
            // 
            // sayackutusu
            // 
            sayackutusu.Anchor = AnchorStyles.None;
            sayackutusu.BackColor = Color.Black;
            sayackutusu.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            sayackutusu.ForeColor = Color.FromArgb(255, 128, 0);
            sayackutusu.Location = new Point(173, 36);
            sayackutusu.Multiline = true;
            sayackutusu.Name = "sayackutusu";
            sayackutusu.ReadOnly = true;
            sayackutusu.Size = new Size(77, 75);
            sayackutusu.TabIndex = 8;
            sayackutusu.TextAlign = HorizontalAlignment.Center;
            // 
            // D
            // 
            D.Anchor = AnchorStyles.None;
            D.BackColor = Color.Black;
            D.FlatStyle = FlatStyle.Flat;
            D.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            D.ForeColor = Color.White;
            D.Location = new Point(375, 408);
            D.Name = "D";
            D.Size = new Size(350, 60);
            D.TabIndex = 7;
            D.UseVisualStyleBackColor = false;
            D.Click += Toplu_Click;
            // 
            // C
            // 
            C.Anchor = AnchorStyles.None;
            C.BackColor = Color.Black;
            C.FlatStyle = FlatStyle.Flat;
            C.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            C.ForeColor = Color.White;
            C.Location = new Point(17, 408);
            C.Name = "C";
            C.Size = new Size(350, 60);
            C.TabIndex = 6;
            C.UseVisualStyleBackColor = false;
            C.Click += Toplu_Click;
            // 
            // B
            // 
            B.Anchor = AnchorStyles.None;
            B.BackColor = Color.Black;
            B.FlatStyle = FlatStyle.Flat;
            B.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            B.ForeColor = Color.White;
            B.Location = new Point(375, 332);
            B.Name = "B";
            B.Size = new Size(350, 60);
            B.TabIndex = 5;
            B.UseVisualStyleBackColor = false;
            B.Click += Toplu_Click;
            // 
            // A
            // 
            A.Anchor = AnchorStyles.None;
            A.BackColor = Color.Black;
            A.FlatStyle = FlatStyle.Flat;
            A.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            A.ForeColor = Color.White;
            A.Location = new Point(19, 332);
            A.Name = "A";
            A.Size = new Size(350, 60);
            A.TabIndex = 4;
            A.UseVisualStyleBackColor = false;
            A.Click += Toplu_Click;
            // 
            // sorukutusu
            // 
            sorukutusu.Anchor = AnchorStyles.None;
            sorukutusu.BackColor = Color.Black;
            sorukutusu.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            sorukutusu.ForeColor = Color.Yellow;
            sorukutusu.Location = new Point(17, 161);
            sorukutusu.Multiline = true;
            sorukutusu.Name = "sorukutusu";
            sorukutusu.ReadOnly = true;
            sorukutusu.Size = new Size(708, 151);
            sorukutusu.TabIndex = 3;
            sorukutusu.TextAlign = HorizontalAlignment.Center;
            // 
            // Seyirci
            // 
            Seyirci.Anchor = AnchorStyles.None;
            Seyirci.BackColor = Color.Black;
            Seyirci.FlatStyle = FlatStyle.Flat;
            Seyirci.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            Seyirci.ForeColor = Color.White;
            Seyirci.Location = new Point(438, 93);
            Seyirci.Name = "Seyirci";
            Seyirci.Size = new Size(182, 32);
            Seyirci.TabIndex = 2;
            Seyirci.Text = "Seyirci";
            Seyirci.UseVisualStyleBackColor = false;
            Seyirci.Click += Seyirci_Click;
            // 
            // Yarı
            // 
            Yarı.Anchor = AnchorStyles.None;
            Yarı.BackColor = Color.Black;
            Yarı.FlatStyle = FlatStyle.Flat;
            Yarı.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            Yarı.ForeColor = Color.White;
            Yarı.Location = new Point(438, 55);
            Yarı.Name = "Yarı";
            Yarı.Size = new Size(182, 32);
            Yarı.TabIndex = 1;
            Yarı.Text = "Yarı Yarıya";
            Yarı.UseVisualStyleBackColor = false;
            Yarı.Click += Yarı_Click;
            // 
            // telefon
            // 
            telefon.Anchor = AnchorStyles.None;
            telefon.BackColor = Color.Black;
            telefon.FlatStyle = FlatStyle.Flat;
            telefon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            telefon.ForeColor = Color.White;
            telefon.Location = new Point(438, 17);
            telefon.Name = "telefon";
            telefon.Size = new Size(182, 32);
            telefon.TabIndex = 0;
            telefon.Text = "Telefon";
            telefon.UseVisualStyleBackColor = false;
            telefon.Click += telefon_Click;
            // 
            // logo
            // 
            logo.Anchor = AnchorStyles.None;
            logo.BackgroundImage = Properties.Resources.kim_milyoner_olmak_ister1;
            logo.Location = new Point(256, 3);
            logo.Name = "logo";
            logo.Size = new Size(176, 152);
            logo.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(btn1000000);
            panel2.Controls.Add(btn500000);
            panel2.Controls.Add(btn250000);
            panel2.Controls.Add(btn125000);
            panel2.Controls.Add(btn64000);
            panel2.Controls.Add(btn32000);
            panel2.Controls.Add(btn16000);
            panel2.Controls.Add(btn8000);
            panel2.Controls.Add(btn4000);
            panel2.Controls.Add(btn2000);
            panel2.Controls.Add(btn1000);
            panel2.Controls.Add(btn500);
            panel2.Location = new Point(801, 30);
            panel2.Name = "panel2";
            panel2.Size = new Size(350, 500);
            panel2.TabIndex = 1;
            // 
            // btn1000000
            // 
            btn1000000.Anchor = AnchorStyles.None;
            btn1000000.BackColor = Color.Black;
            btn1000000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn1000000.ForeColor = Color.Yellow;
            btn1000000.Location = new Point(22, 36);
            btn1000000.Name = "btn1000000";
            btn1000000.Size = new Size(299, 30);
            btn1000000.TabIndex = 17;
            btn1000000.Text = "1.000.000 TL";
            btn1000000.UseVisualStyleBackColor = false;
            // 
            // btn500000
            // 
            btn500000.Anchor = AnchorStyles.None;
            btn500000.BackColor = Color.Black;
            btn500000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn500000.ForeColor = Color.Yellow;
            btn500000.Location = new Point(22, 72);
            btn500000.Name = "btn500000";
            btn500000.Size = new Size(299, 30);
            btn500000.TabIndex = 16;
            btn500000.Text = "500.000 TL";
            btn500000.UseVisualStyleBackColor = false;
            // 
            // btn250000
            // 
            btn250000.Anchor = AnchorStyles.None;
            btn250000.BackColor = Color.Black;
            btn250000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn250000.ForeColor = Color.Yellow;
            btn250000.Location = new Point(22, 108);
            btn250000.Name = "btn250000";
            btn250000.Size = new Size(299, 30);
            btn250000.TabIndex = 15;
            btn250000.Text = "250.000 TL";
            btn250000.UseVisualStyleBackColor = false;
            // 
            // btn125000
            // 
            btn125000.Anchor = AnchorStyles.None;
            btn125000.BackColor = Color.Black;
            btn125000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn125000.ForeColor = Color.Yellow;
            btn125000.Location = new Point(22, 144);
            btn125000.Name = "btn125000";
            btn125000.Size = new Size(299, 30);
            btn125000.TabIndex = 14;
            btn125000.Text = "125.000 TL";
            btn125000.UseVisualStyleBackColor = false;
            // 
            // btn64000
            // 
            btn64000.Anchor = AnchorStyles.None;
            btn64000.BackColor = Color.Black;
            btn64000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn64000.ForeColor = Color.Yellow;
            btn64000.Location = new Point(22, 180);
            btn64000.Name = "btn64000";
            btn64000.Size = new Size(299, 30);
            btn64000.TabIndex = 13;
            btn64000.Text = "64.000 TL";
            btn64000.UseVisualStyleBackColor = false;
            // 
            // btn32000
            // 
            btn32000.Anchor = AnchorStyles.None;
            btn32000.BackColor = Color.Black;
            btn32000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn32000.ForeColor = Color.Yellow;
            btn32000.Location = new Point(22, 216);
            btn32000.Name = "btn32000";
            btn32000.Size = new Size(299, 30);
            btn32000.TabIndex = 12;
            btn32000.Text = "32.000 TL";
            btn32000.UseVisualStyleBackColor = false;
            // 
            // btn16000
            // 
            btn16000.Anchor = AnchorStyles.None;
            btn16000.BackColor = Color.Black;
            btn16000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn16000.ForeColor = Color.Yellow;
            btn16000.Location = new Point(22, 252);
            btn16000.Name = "btn16000";
            btn16000.Size = new Size(299, 30);
            btn16000.TabIndex = 11;
            btn16000.Text = "16.000 TL";
            btn16000.UseVisualStyleBackColor = false;
            // 
            // btn8000
            // 
            btn8000.Anchor = AnchorStyles.None;
            btn8000.BackColor = Color.Black;
            btn8000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn8000.ForeColor = Color.Yellow;
            btn8000.Location = new Point(22, 288);
            btn8000.Name = "btn8000";
            btn8000.Size = new Size(299, 30);
            btn8000.TabIndex = 10;
            btn8000.Text = "8.000 TL";
            btn8000.UseVisualStyleBackColor = false;
            // 
            // btn4000
            // 
            btn4000.Anchor = AnchorStyles.None;
            btn4000.BackColor = Color.Black;
            btn4000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn4000.ForeColor = Color.Yellow;
            btn4000.Location = new Point(22, 324);
            btn4000.Name = "btn4000";
            btn4000.Size = new Size(299, 30);
            btn4000.TabIndex = 9;
            btn4000.Text = "4.000 TL";
            btn4000.UseVisualStyleBackColor = false;
            // 
            // btn2000
            // 
            btn2000.Anchor = AnchorStyles.None;
            btn2000.BackColor = Color.Black;
            btn2000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn2000.ForeColor = Color.Yellow;
            btn2000.Location = new Point(22, 360);
            btn2000.Name = "btn2000";
            btn2000.Size = new Size(299, 30);
            btn2000.TabIndex = 8;
            btn2000.Text = "2.000 TL";
            btn2000.UseVisualStyleBackColor = false;
            // 
            // btn1000
            // 
            btn1000.Anchor = AnchorStyles.None;
            btn1000.BackColor = Color.Black;
            btn1000.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn1000.ForeColor = Color.Yellow;
            btn1000.Location = new Point(22, 396);
            btn1000.Name = "btn1000";
            btn1000.Size = new Size(299, 30);
            btn1000.TabIndex = 7;
            btn1000.Text = "1.000 TL";
            btn1000.UseVisualStyleBackColor = false;
            // 
            // btn500
            // 
            btn500.Anchor = AnchorStyles.None;
            btn500.BackColor = Color.Black;
            btn500.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            btn500.ForeColor = Color.Yellow;
            btn500.Location = new Point(22, 432);
            btn500.Name = "btn500";
            btn500.Size = new Size(299, 30);
            btn500.TabIndex = 6;
            btn500.Text = "500 TL";
            btn500.UseVisualStyleBackColor = false;
            // 
            // Sayac
            // 
            Sayac.Tick += timer1_Tick;
            // 
            // soru
            // 
            soru.Tick += soru_Tick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.pngtree_blue_violet_atmosphere_starry_light_effect_background_design_picture_image_978839;
            ClientSize = new Size(1182, 553);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "f7f7";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel logo;
        private Button Seyirci;
        private Button Yarı;
        private Button telefon;
        private System.Windows.Forms.Timer Sayac;
        private Button A;
        private TextBox sorukutusu;
        private Button D;
        private Button C;
        private Button B;
        private TextBox sayackutusu;
        private Button btn1000000;
        private Button btn500000;
        private Button btn250000;
        private Button btn125000;
        private Button btn64000;
        private Button btn32000;
        private Button btn16000;
        private Button btn8000;
        private Button btn4000;
        private Button btn2000;
        private Button btn1000;
        private Button btn500;
        private TextBox textBox3;
        private System.Windows.Forms.Timer soru;
    }
}
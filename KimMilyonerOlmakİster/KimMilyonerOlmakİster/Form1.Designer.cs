namespace KimMilyonerOlmakİster
{
    partial class GirisEkrani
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
            panel1 = new Panel();
            klavuz = new Button();
            basla = new Button();
            panel2 = new Panel();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(klavuz);
            panel1.Controls.Add(basla);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(400, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 500);
            panel1.TabIndex = 0;
            // 
            // klavuz
            // 
            klavuz.Anchor = AnchorStyles.None;
            klavuz.BackColor = Color.Black;
            klavuz.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            klavuz.ForeColor = Color.White;
            klavuz.Location = new Point(80, 287);
            klavuz.Name = "klavuz";
            klavuz.Size = new Size(250, 50);
            klavuz.TabIndex = 2;
            klavuz.Text = "Nasıl Oynanır?";
            klavuz.UseVisualStyleBackColor = false;
            klavuz.Click += klavuz_Click;
            // 
            // basla
            // 
            basla.Anchor = AnchorStyles.None;
            basla.BackColor = Color.Black;
            basla.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            basla.ForeColor = Color.White;
            basla.ImageKey = "(yok)";
            basla.Location = new Point(80, 231);
            basla.Name = "basla";
            basla.Size = new Size(250, 50);
            basla.TabIndex = 1;
            basla.Text = "Başlat";
            basla.UseVisualStyleBackColor = false;
            basla.Click += basla_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BackgroundImage = Properties.Resources.kim_milyoner_olmak_ister1;
            panel2.Location = new Point(107, 35);
            panel2.Name = "panel2";
            panel2.Size = new Size(198, 153);
            panel2.TabIndex = 0;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.Black;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic);
            button1.ForeColor = Color.White;
            button1.ImageKey = "(yok)";
            button1.Location = new Point(80, 343);
            button1.Name = "button1";
            button1.Size = new Size(250, 50);
            button1.TabIndex = 3;
            button1.Text = "Çıkış";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // GirisEkrani
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.pngtree_blue_violet_atmosphere_starry_light_effect_background_design_picture_image_978839;
            ClientSize = new Size(1182, 553);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "GirisEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kim Milyoner Olmak İster";
            Load += GirisEkrani_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button klavuz;
        private Button basla;
        private Panel panel2;
        private Button button1;
    }
}

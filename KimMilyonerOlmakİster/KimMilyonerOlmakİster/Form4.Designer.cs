namespace KimMilyonerOlmakİster
{
    partial class Form4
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(50, 12);
            button1.Name = "button1";
            button1.Size = new Size(400, 100);
            button1.TabIndex = 0;
            button1.Text = "Mehmet";
            button1.UseVisualStyleBackColor = false;
            button1.Click += aramatoplu_Clik;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(50, 118);
            button2.Name = "button2";
            button2.Size = new Size(400, 100);
            button2.TabIndex = 1;
            button2.Text = "Aslı";
            button2.UseVisualStyleBackColor = false;
            button2.Click += aramatoplu_Clik;
            // 
            // button3
            // 
            button3.BackColor = Color.Black;
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(50, 224);
            button3.Name = "button3";
            button3.Size = new Size(400, 100);
            button3.TabIndex = 2;
            button3.Text = "İlker";
            button3.UseVisualStyleBackColor = false;
            button3.Click += aramatoplu_Clik;
            // 
            // button4
            // 
            button4.BackColor = Color.Black;
            button4.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(50, 330);
            button4.Name = "button4";
            button4.Size = new Size(400, 100);
            button4.TabIndex = 3;
            button4.Text = "Ayşe";
            button4.UseVisualStyleBackColor = false;
            button4.Click += aramatoplu_Clik;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.pngtree_blue_violet_atmosphere_starry_light_effect_background_design_picture_image_978839;
            ClientSize = new Size(506, 446);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Telefon Joker";
            Load += Form4_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}
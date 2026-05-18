namespace KimMilyonerOlmakİster
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            geridön = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // geridön
            // 
            geridön.Anchor = AnchorStyles.None;
            geridön.BackColor = Color.Black;
            geridön.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold | FontStyle.Italic);
            geridön.ForeColor = Color.White;
            geridön.Location = new Point(400, 425);
            geridön.Name = "geridön";
            geridön.Size = new Size(400, 50);
            geridön.TabIndex = 7;
            geridön.Text = "Geri Dön";
            geridön.UseVisualStyleBackColor = false;
            geridön.Click += geridön_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(170, 59);
            label1.Name = "label1";
            label1.Size = new Size(847, 338);
            label1.TabIndex = 8;
            label1.Text = resources.GetString("label1.Text");
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.pngtree_blue_violet_atmosphere_starry_light_effect_background_design_picture_image_978839;
            ClientSize = new Size(1182, 553);
            Controls.Add(label1);
            Controls.Add(geridön);
            MaximizeBox = false;
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kim Milyoner Olmak İster";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button geridön;
        private Label label1;
    }
}
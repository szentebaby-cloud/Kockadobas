namespace Tombos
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
            txtSzam = new TextBox();
            btnHozzaad = new Button();
            lblOsszeg = new Label();
            SuspendLayout();
            // 
            // txtSzam
            // 
            txtSzam.Location = new Point(328, 185);
            txtSzam.Name = "txtSzam";
            txtSzam.Size = new Size(108, 23);
            txtSzam.TabIndex = 0;
            // 
            // btnHozzaad
            // 
            btnHozzaad.BackColor = SystemColors.ActiveCaption;
            btnHozzaad.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnHozzaad.Location = new Point(314, 255);
            btnHozzaad.Name = "btnHozzaad";
            btnHozzaad.Size = new Size(137, 45);
            btnHozzaad.TabIndex = 1;
            btnHozzaad.Text = "Hozzáad";
            btnHozzaad.UseVisualStyleBackColor = false;
            btnHozzaad.Click += btnHozzaad_Click_1;
            // 
            // lblOsszeg
            // 
            lblOsszeg.AutoSize = true;
            lblOsszeg.BackColor = SystemColors.ButtonFace;
            lblOsszeg.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblOsszeg.Location = new Point(328, 108);
            lblOsszeg.Name = "lblOsszeg";
            lblOsszeg.Size = new Size(73, 25);
            lblOsszeg.TabIndex = 2;
            lblOsszeg.Text = "Összeg";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblOsszeg);
            Controls.Add(btnHozzaad);
            Controls.Add(txtSzam);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSzam;
        private Button btnHozzaad;
        private Label lblOsszeg;
    }
}

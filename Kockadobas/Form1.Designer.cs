namespace Kockadobas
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
            btnDob = new Button();
            SuspendLayout();
            // 
            // btnDob
            // 
            btnDob.BackColor = SystemColors.ButtonShadow;
            btnDob.FlatAppearance.BorderColor = Color.Black;
            btnDob.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnDob.Location = new Point(313, 305);
            btnDob.Name = "btnDob";
            btnDob.Size = new Size(174, 56);
            btnDob.TabIndex = 0;
            btnDob.Text = "Dobás";
            btnDob.UseVisualStyleBackColor = false;
            btnDob.Click += btnDob_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDob);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnDob;
    }
}

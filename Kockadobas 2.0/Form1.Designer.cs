namespace Kockadobas_2._0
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
            btnJ1 = new Button();
            pbJ1 = new ProgressBar();
            pbJ2 = new ProgressBar();
            btnJ2 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnJ1
            // 
            btnJ1.BackColor = SystemColors.ActiveCaption;
            btnJ1.Font = new Font("Book Antiqua", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnJ1.ForeColor = SystemColors.ActiveCaptionText;
            btnJ1.Location = new Point(184, 350);
            btnJ1.Name = "btnJ1";
            btnJ1.Size = new Size(117, 53);
            btnJ1.TabIndex = 0;
            btnJ1.Text = "1. játékos dob";
            btnJ1.UseVisualStyleBackColor = false;
            btnJ1.Click += btnJ1_Click;
            // 
            // pbJ1
            // 
            pbJ1.ForeColor = Color.LimeGreen;
            pbJ1.Location = new Point(161, 108);
            pbJ1.Maximum = 21;
            pbJ1.Name = "pbJ1";
            pbJ1.Size = new Size(164, 23);
            pbJ1.TabIndex = 2;
            // 
            // pbJ2
            // 
            pbJ2.ForeColor = Color.Lime;
            pbJ2.Location = new Point(482, 108);
            pbJ2.Maximum = 21;
            pbJ2.Name = "pbJ2";
            pbJ2.Size = new Size(164, 23);
            pbJ2.TabIndex = 3;
            // 
            // btnJ2
            // 
            btnJ2.BackColor = SystemColors.ActiveCaption;
            btnJ2.Font = new Font("Book Antiqua", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnJ2.ForeColor = SystemColors.ActiveCaptionText;
            btnJ2.Location = new Point(505, 350);
            btnJ2.Name = "btnJ2";
            btnJ2.Size = new Size(117, 53);
            btnJ2.TabIndex = 5;
            btnJ2.Text = "2. játékos dob";
            btnJ2.UseVisualStyleBackColor = false;
            btnJ2.Click += btnJ2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 18F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(312, 9);
            label1.Name = "label1";
            label1.Size = new Size(178, 28);
            label1.TabIndex = 6;
            label1.Text = "Kockadobás 21";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnJ2);
            Controls.Add(pbJ2);
            Controls.Add(pbJ1);
            Controls.Add(btnJ1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnJ1;
        private ProgressBar pbJ1;
        private ProgressBar pbJ2;
        private Button btnJ2;
        private Label label1;
    }
}

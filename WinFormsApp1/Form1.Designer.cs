namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            label2 = new Label();
            label3 = new Label();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("굴림체", 22F, FontStyle.Bold, GraphicsUnit.Point, 129);
            label1.Location = new Point(420, 111);
            label1.Name = "label1";
            label1.Size = new Size(154, 44);
            label1.TabIndex = 0;
            label1.Text = "유예빈";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Image = Properties.Resources.picture01_jh;
            pictureBox1.Location = new Point(85, 74);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(284, 366);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            pictureBox1.MouseEnter += pictureBox1_MouseEnter;
            pictureBox1.MouseLeave += pictureBox1_MouseLeave_1;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(257, 446);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 2;
            button1.Text = "사진 변경";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.ForeColor = Color.SeaShell;
            button2.Location = new Point(723, 492);
            button2.Name = "button2";
            button2.Size = new Size(158, 34);
            button2.TabIndex = 3;
            button2.Text = "배경색상 변경";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("굴림체", 12F);
            label2.Location = new Point(433, 191);
            label2.Name = "label2";
            label2.Size = new Size(322, 24);
            label2.TabIndex = 4;
            label2.Text = "컴퓨터학부 컴퓨터SW 재학생";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("굴림체", 12F);
            label3.Location = new Point(433, 247);
            label3.Name = "label3";
            label3.Size = new Size(226, 24);
            label3.TabIndex = 5;
            label3.Text = "timunbin@naver.com";
            label3.Click += label3_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Kristen ITC", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.Highlight;
            button3.Location = new Point(433, 302);
            button3.Name = "button3";
            button3.Size = new Size(126, 40);
            button3.TabIndex = 6;
            button3.Text = "GitHub";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(916, 556);
            Controls.Add(button3);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Button button1;
        private Button button2;
        private Label label2;
        private Label label3;
        private Button button3;
    }
}

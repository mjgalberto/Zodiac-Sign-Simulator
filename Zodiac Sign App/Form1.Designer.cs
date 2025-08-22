namespace Zodiac_Sign_App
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
            Header = new Label();
            ZodiacImage = new PictureBox();
            Input = new TextBox();
            Description = new Label();
            label4 = new Label();
            Enter = new Button();
            ZodiacName = new Label();
            ((System.ComponentModel.ISupportInitialize)ZodiacImage).BeginInit();
            SuspendLayout();
            // 
            // Header
            // 
            Header.AutoSize = true;
            Header.Font = new Font("Originals is Out", 30F, FontStyle.Regular, GraphicsUnit.Point);
            Header.ForeColor = Color.White;
            Header.Location = new Point(351, 38);
            Header.Name = "Header";
            Header.Size = new Size(631, 128);
            Header.TabIndex = 0;
            Header.Text = "Zodiac Sign";
            Header.Click += label1_Click;
            // 
            // ZodiacImage
            // 
            ZodiacImage.Image = Properties.Resources.QuestionMark1;
            ZodiacImage.Location = new Point(390, 206);
            ZodiacImage.Name = "ZodiacImage";
            ZodiacImage.Size = new Size(534, 340);
            ZodiacImage.SizeMode = PictureBoxSizeMode.Zoom;
            ZodiacImage.TabIndex = 1;
            ZodiacImage.TabStop = false;
            // 
            // Input
            // 
            Input.BackColor = Color.FromArgb(255, 192, 128);
            Input.BorderStyle = BorderStyle.None;
            Input.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point);
            Input.ForeColor = SystemColors.Window;
            Input.Location = new Point(447, 636);
            Input.Name = "Input";
            Input.Size = new Size(411, 37);
            Input.TabIndex = 2;
            Input.TextAlign = HorizontalAlignment.Center;
            Input.TextChanged += Input_TextChanged;
            // 
            // Description
            // 
            Description.Font = new Font("Century Gothic", 10F, FontStyle.Regular, GraphicsUnit.Point);
            Description.ForeColor = Color.White;
            Description.Location = new Point(390, 549);
            Description.Name = "Description";
            Description.Size = new Size(534, 54);
            Description.TabIndex = 3;
            Description.Text = "Know your traits!";
            Description.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Newake Demo", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(255, 192, 192);
            label4.Location = new Point(578, 603);
            label4.Name = "label4";
            label4.Size = new Size(165, 30);
            label4.TabIndex = 5;
            label4.Text = "BIRTH YEAR:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // Enter
            // 
            Enter.BackColor = Color.Lavender;
            Enter.BackgroundImageLayout = ImageLayout.Center;
            Enter.ForeColor = Color.Indigo;
            Enter.Location = new Point(599, 679);
            Enter.Name = "Enter";
            Enter.Size = new Size(112, 34);
            Enter.TabIndex = 6;
            Enter.Text = "Enter";
            Enter.UseVisualStyleBackColor = false;
            Enter.Click += Enter_Click;
            // 
            // ZodiacName
            // 
            ZodiacName.Font = new Font("Newake Demo", 20F, FontStyle.Bold, GraphicsUnit.Point);
            ZodiacName.ForeColor = Color.FromArgb(255, 224, 192);
            ZodiacName.Location = new Point(390, 166);
            ZodiacName.Name = "ZodiacName";
            ZodiacName.Size = new Size(534, 54);
            ZodiacName.TabIndex = 7;
            ZodiacName.Text = "WHAT'S YOUR HOROSCOPE?";
            ZodiacName.TextAlign = ContentAlignment.MiddleCenter;
            ZodiacName.Click += ZodiacName_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ZS_bg;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1316, 737);
            Controls.Add(ZodiacName);
            Controls.Add(Enter);
            Controls.Add(label4);
            Controls.Add(Description);
            Controls.Add(Input);
            Controls.Add(ZodiacImage);
            Controls.Add(Header);
            Name = "Form1";
            Text = "Zodiac Sign";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ZodiacImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Header;
        private PictureBox ZodiacImage;
        private TextBox Input;
        private Label Description;
        private Label label4;
        private Button Enter;
        private Label ZodiacName;
        private TextBox textBox1;
    }
}
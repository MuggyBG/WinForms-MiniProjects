namespace TextEditor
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
            btnBold = new Button();
            btnUnderline = new Button();
            btnItalic = new Button();
            btnCenter = new Button();
            labSize = new Label();
            tbSize = new TextBox();
            btnOpen = new Button();
            btnSave = new Button();
            richTextBox1 = new RichTextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnBold
            // 
            btnBold.Location = new Point(7, 10);
            btnBold.Name = "btnBold";
            btnBold.Size = new Size(75, 23);
            btnBold.TabIndex = 0;
            btnBold.Text = "Bold";
            btnBold.UseVisualStyleBackColor = true;
            btnBold.Click += btnBold_Click;
            // 
            // btnUnderline
            // 
            btnUnderline.Location = new Point(88, 10);
            btnUnderline.Name = "btnUnderline";
            btnUnderline.Size = new Size(75, 23);
            btnUnderline.TabIndex = 1;
            btnUnderline.Text = "Underline";
            btnUnderline.UseVisualStyleBackColor = true;
            btnUnderline.Click += btnUnderline_Click;
            // 
            // btnItalic
            // 
            btnItalic.Location = new Point(169, 10);
            btnItalic.Name = "btnItalic";
            btnItalic.Size = new Size(75, 23);
            btnItalic.TabIndex = 2;
            btnItalic.Text = "Italic";
            btnItalic.UseVisualStyleBackColor = true;
            btnItalic.Click += btnItalic_Click;
            // 
            // btnCenter
            // 
            btnCenter.Location = new Point(250, 10);
            btnCenter.Name = "btnCenter";
            btnCenter.Size = new Size(75, 23);
            btnCenter.TabIndex = 3;
            btnCenter.Text = "Center";
            btnCenter.UseVisualStyleBackColor = true;
            btnCenter.Click += btnCenter_Click;
            // 
            // labSize
            // 
            labSize.AutoSize = true;
            labSize.Location = new Point(331, 14);
            labSize.Name = "labSize";
            labSize.Size = new Size(47, 15);
            labSize.TabIndex = 4;
            labSize.Text = "Размер";
            // 
            // tbSize
            // 
            tbSize.Location = new Point(384, 10);
            tbSize.Name = "tbSize";
            tbSize.Size = new Size(91, 23);
            tbSize.TabIndex = 5;
            tbSize.Text = "10";
            tbSize.KeyPress += tbSize_KeyPress;
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(481, 10);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(75, 23);
            btnOpen.TabIndex = 6;
            btnOpen.Text = "Отвори";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(562, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 7;
            btnSave.Text = "Запиши";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(700, 409);
            richTextBox1.TabIndex = 8;
            richTextBox1.Text = "";
            richTextBox1.LinkClicked += richTextBox1_LinkClicked;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoSize = true;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnBold);
            panel1.Controls.Add(btnUnderline);
            panel1.Controls.Add(btnOpen);
            panel1.Controls.Add(btnItalic);
            panel1.Controls.Add(tbSize);
            panel1.Controls.Add(btnCenter);
            panel1.Controls.Add(labSize);
            panel1.Location = new Point(1, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(706, 455);
            panel1.TabIndex = 9;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.AutoSize = true;
            panel2.Controls.Add(richTextBox1);
            panel2.Location = new Point(3, 43);
            panel2.Name = "panel2";
            panel2.Size = new Size(700, 409);
            panel2.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(707, 456);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Елементарен текстов редактор";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBold;
        private Button btnUnderline;
        private Button btnItalic;
        private Button btnCenter;
        private Label labSize;
        private TextBox tbSize;
        private Button btnOpen;
        private Button btnSave;
        private RichTextBox richTextBox1;
        private Panel panel1;
        private Panel panel2;
        const string MyFile = "Test.rtf";
    }

}

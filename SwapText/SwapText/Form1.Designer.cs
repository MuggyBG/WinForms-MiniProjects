namespace TextboxSwap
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
            botBtn = new Button();
            topBtn = new Button();
            textBox1 = new TextBox();
            richTextBox1 = new RichTextBox();
            label1 = new Label();
            splitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // botBtn
            // 
            botBtn.AutoSize = true;
            botBtn.Location = new Point(463, 90);
            botBtn.Name = "botBtn";
            botBtn.Size = new Size(94, 30);
            botBtn.TabIndex = 0;
            botBtn.Text = "Swap";
            botBtn.UseVisualStyleBackColor = true;
            botBtn.Click += botBtn_Click;
            // 
            // topBtn
            // 
            topBtn.AutoSize = true;
            topBtn.Location = new Point(463, 54);
            topBtn.Name = "topBtn";
            topBtn.Size = new Size(94, 30);
            topBtn.TabIndex = 2;
            topBtn.Text = "Swap";
            topBtn.UseVisualStyleBackColor = true;
            topBtn.Click += topBtn_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(199, 73);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Това е TextBox.";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(644, 145);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "Този елемент е RichTextBox.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(143, 76);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 6;
            label1.Text = "label1";
            // 
            // splitContainer1
            // 
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(topBtn);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(botBtn);
            splitContainer1.Panel1.Controls.Add(textBox1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(richTextBox1);
            splitContainer1.Size = new Size(644, 324);
            splitContainer1.SplitterDistance = 175;
            splitContainer1.TabIndex = 7;
            // 
            // Form1
            // 
            AcceptButton = topBtn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 336);
            Controls.Add(splitContainer1);
            MinimumSize = new Size(400, 200);
            Name = "Form1";
            Text = "Form1";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button botBtn;
        private Button topBtn;
        private TextBox textBox1;
        private RichTextBox richTextBox1;
        private Label label1;
        private SplitContainer splitContainer1;
    }
}

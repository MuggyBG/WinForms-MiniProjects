namespace TitleSwap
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
            btnEN = new Button();
            btnBG = new Button();
            btnOK = new Button();
            SuspendLayout();
            // 
            // btnEN
            // 
            btnEN.BackgroundImage = (Image)resources.GetObject("btnEN.BackgroundImage");
            btnEN.BackgroundImageLayout = ImageLayout.Stretch;
            btnEN.FlatStyle = FlatStyle.Popup;
            btnEN.ImageAlign = ContentAlignment.MiddleLeft;
            btnEN.Location = new Point(146, 63);
            btnEN.Name = "btnEN";
            btnEN.RightToLeft = RightToLeft.No;
            btnEN.Size = new Size(171, 64);
            btnEN.TabIndex = 0;
            btnEN.Text = "English";
            btnEN.TextAlign = ContentAlignment.MiddleRight;
            btnEN.UseVisualStyleBackColor = true;
            btnEN.Click += btnEN_Click;
            // 
            // btnBG
            // 
            btnBG.BackgroundImage = (Image)resources.GetObject("btnBG.BackgroundImage");
            btnBG.BackgroundImageLayout = ImageLayout.Stretch;
            btnBG.ImageAlign = ContentAlignment.MiddleLeft;
            btnBG.Location = new Point(393, 63);
            btnBG.Name = "btnBG";
            btnBG.Size = new Size(171, 64);
            btnBG.TabIndex = 1;
            btnBG.Text = "Bulgarian";
            btnBG.TextAlign = ContentAlignment.MiddleRight;
            btnBG.UseVisualStyleBackColor = true;
            btnBG.Click += btnBG_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(290, 168);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(139, 52);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOK);
            Controls.Add(btnBG);
            Controls.Add(btnEN);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnEN;
        private Button btnBG;
        private Button btnOK;
    }
}

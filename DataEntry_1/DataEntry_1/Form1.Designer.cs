namespace DataEntry_1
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
            tbResult = new TextBox();
            labResult = new Label();
            btnHelp = new Button();
            btnOK = new Button();
            tbAdress = new TextBox();
            labAdress = new Label();
            tbAge = new TextBox();
            labAge = new Label();
            tbProf = new TextBox();
            labProf = new Label();
            tbName = new TextBox();
            labName = new Label();
            SuspendLayout();
            // 
            // tbResult
            // 
            tbResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbResult.Location = new Point(42, 271);
            tbResult.Margin = new Padding(3, 2, 3, 2);
            tbResult.Multiline = true;
            tbResult.Name = "tbResult";
            tbResult.ReadOnly = true;
            tbResult.ScrollBars = ScrollBars.Vertical;
            tbResult.Size = new Size(653, 204);
            tbResult.TabIndex = 24;
            // 
            // labResult
            // 
            labResult.AutoSize = true;
            labResult.Location = new Point(42, 238);
            labResult.Name = "labResult";
            labResult.Size = new Size(54, 15);
            labResult.TabIndex = 23;
            labResult.Text = "Резултат";
            // 
            // btnHelp
            // 
            btnHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHelp.CausesValidation = false;
            btnHelp.Location = new Point(648, 64);
            btnHelp.Margin = new Padding(3, 2, 3, 2);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(82, 22);
            btnHelp.TabIndex = 22;
            btnHelp.Text = "HELP ME";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOK.Location = new Point(648, 22);
            btnOK.Margin = new Padding(3, 2, 3, 2);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(82, 22);
            btnOK.TabIndex = 21;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // tbAdress
            // 
            tbAdress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbAdress.Location = new Point(129, 62);
            tbAdress.Margin = new Padding(3, 2, 3, 2);
            tbAdress.Multiline = true;
            tbAdress.Name = "tbAdress";
            tbAdress.ScrollBars = ScrollBars.Vertical;
            tbAdress.Size = new Size(472, 60);
            tbAdress.TabIndex = 20;
            tbAdress.Validating += tbAdress_Validating;
            // 
            // labAdress
            // 
            labAdress.AutoSize = true;
            labAdress.Location = new Point(42, 67);
            labAdress.Name = "labAdress";
            labAdress.Size = new Size(40, 15);
            labAdress.TabIndex = 19;
            labAdress.Text = "Адрес";
            // 
            // tbAge
            // 
            tbAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbAge.Location = new Point(129, 194);
            tbAge.Margin = new Padding(3, 2, 3, 2);
            tbAge.Name = "tbAge";
            tbAge.Size = new Size(349, 23);
            tbAge.TabIndex = 18;
            tbAge.KeyUp += tbAge_KeyUp;
            tbAge.Validating += tbAge_Validating;
            // 
            // labAge
            // 
            labAge.AutoSize = true;
            labAge.Location = new Point(42, 194);
            labAge.Name = "labAge";
            labAge.Size = new Size(50, 15);
            labAge.TabIndex = 17;
            labAge.Text = "Възраст";
            // 
            // tbProf
            // 
            tbProf.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbProf.Location = new Point(129, 143);
            tbProf.Margin = new Padding(3, 2, 3, 2);
            tbProf.Name = "tbProf";
            tbProf.Size = new Size(472, 23);
            tbProf.TabIndex = 16;
            // 
            // labProf
            // 
            labProf.AutoSize = true;
            labProf.Location = new Point(42, 143);
            labProf.Name = "labProf";
            labProf.Size = new Size(64, 15);
            labProf.TabIndex = 15;
            labProf.Text = "Професия";
            // 
            // tbName
            // 
            tbName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbName.Location = new Point(129, 22);
            tbName.Margin = new Padding(3, 2, 3, 2);
            tbName.Name = "tbName";
            tbName.Size = new Size(472, 23);
            tbName.TabIndex = 14;
            // 
            // labName
            // 
            labName.AutoSize = true;
            labName.Location = new Point(42, 22);
            labName.Name = "labName";
            labName.Size = new Size(31, 15);
            labName.TabIndex = 13;
            labName.Text = "Име";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 496);
            Controls.Add(tbResult);
            Controls.Add(labResult);
            Controls.Add(btnHelp);
            Controls.Add(btnOK);
            Controls.Add(tbAdress);
            Controls.Add(labAdress);
            Controls.Add(tbAge);
            Controls.Add(labAge);
            Controls.Add(tbProf);
            Controls.Add(labProf);
            Controls.Add(tbName);
            Controls.Add(labName);
            Margin = new Padding(3, 2, 3, 2);
            MaximumSize = new Size(807, 550);
            MinimumSize = new Size(772, 520);
            Name = "Form1";
            Text = "Въвеждане на лични данни";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbResult;
        private Label labResult;
        private Button btnHelp;
        private Button btnOK;
        private TextBox tbAdress;
        private Label labAdress;
        private TextBox tbAge;
        private Label labAge;
        private TextBox tbProf;
        private Label labProf;
        private TextBox tbName;
        private Label labName;
    }
}

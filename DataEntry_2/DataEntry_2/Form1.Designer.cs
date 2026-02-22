namespace DataEntry_2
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
            labProf = new Label();
            tbName = new TextBox();
            labName = new Label();
            cbProgrammer = new CheckBox();
            groupBox1 = new GroupBox();
            rbFemale = new RadioButton();
            rbMale = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tbResult
            // 
            tbResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbResult.Location = new Point(45, 537);
            tbResult.Multiline = true;
            tbResult.Name = "tbResult";
            tbResult.ReadOnly = true;
            tbResult.ScrollBars = ScrollBars.Vertical;
            tbResult.Size = new Size(731, 213);
            tbResult.TabIndex = 24;
            // 
            // labResult
            // 
            labResult.AutoSize = true;
            labResult.Location = new Point(45, 484);
            labResult.Name = "labResult";
            labResult.Size = new Size(67, 20);
            labResult.TabIndex = 23;
            labResult.Text = "Резултат";
            // 
            // btnHelp
            // 
            btnHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHelp.CausesValidation = false;
            btnHelp.Location = new Point(720, 85);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(94, 29);
            btnHelp.TabIndex = 22;
            btnHelp.Text = "HELP ME";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOK.Location = new Point(720, 30);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 21;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // tbAdress
            // 
            tbAdress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbAdress.Location = new Point(147, 82);
            tbAdress.Multiline = true;
            tbAdress.Name = "tbAdress";
            tbAdress.ScrollBars = ScrollBars.Vertical;
            tbAdress.Size = new Size(519, 141);
            tbAdress.TabIndex = 20;
            tbAdress.TextChanged += textBox_TextChanged;
            tbAdress.Validating += tbAdress_Validating;
            // 
            // labAdress
            // 
            labAdress.AutoSize = true;
            labAdress.Location = new Point(48, 89);
            labAdress.Name = "labAdress";
            labAdress.Size = new Size(51, 20);
            labAdress.TabIndex = 19;
            labAdress.Text = "Адрес";
            // 
            // tbAge
            // 
            tbAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbAge.Location = new Point(147, 433);
            tbAge.Name = "tbAge";
            tbAge.Size = new Size(143, 27);
            tbAge.TabIndex = 18;
            tbAge.TextChanged += textBox_TextChanged;
            tbAge.KeyPress += tbAge_KeyPress;
            tbAge.KeyUp += tbAge_KeyUp;
            // 
            // labAge
            // 
            labAge.AutoSize = true;
            labAge.Location = new Point(48, 433);
            labAge.Name = "labAge";
            labAge.Size = new Size(64, 20);
            labAge.TabIndex = 17;
            labAge.Text = "Възраст";
            // 
            // labProf
            // 
            labProf.AutoSize = true;
            labProf.Location = new Point(48, 239);
            labProf.Name = "labProf";
            labProf.Size = new Size(94, 20);
            labProf.TabIndex = 15;
            labProf.Text = "Програмист";
            // 
            // tbName
            // 
            tbName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbName.Location = new Point(147, 30);
            tbName.Name = "tbName";
            tbName.Size = new Size(519, 27);
            tbName.TabIndex = 14;
            tbName.TextChanged += textBox_TextChanged;
            // 
            // labName
            // 
            labName.AutoSize = true;
            labName.Location = new Point(48, 30);
            labName.Name = "labName";
            labName.Size = new Size(39, 20);
            labName.TabIndex = 13;
            labName.Text = "Име";
            // 
            // cbProgrammer
            // 
            cbProgrammer.AutoSize = true;
            cbProgrammer.Location = new Point(147, 242);
            cbProgrammer.Name = "cbProgrammer";
            cbProgrammer.Size = new Size(18, 17);
            cbProgrammer.TabIndex = 25;
            cbProgrammer.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFemale);
            groupBox1.Controls.Add(rbMale);
            groupBox1.Location = new Point(48, 292);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "Пол";
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(54, 79);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(68, 24);
            rbFemale.TabIndex = 27;
            rbFemale.TabStop = true;
            rbFemale.Text = "Жена";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Location = new Point(54, 39);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(63, 24);
            rbMale.TabIndex = 28;
            rbMale.TabStop = true;
            rbMale.Text = "Мъж";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 762);
            Controls.Add(groupBox1);
            Controls.Add(cbProgrammer);
            Controls.Add(tbResult);
            Controls.Add(labResult);
            Controls.Add(btnHelp);
            Controls.Add(btnOK);
            Controls.Add(tbAdress);
            Controls.Add(labAdress);
            Controls.Add(tbAge);
            Controls.Add(labAge);
            Controls.Add(labProf);
            Controls.Add(tbName);
            Controls.Add(labName);
            MaximumSize = new Size(950, 900);
            MinimumSize = new Size(880, 680);
            Name = "Form1";
            Text = "Въвеждане на лични данни";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private Label labProf;
        private TextBox tbName;
        private Label labName;

        #endregion

        private CheckBox cbProgrammer;
        private GroupBox groupBox1;
        private RadioButton rbFemale;
        private RadioButton rbMale;
    }
}

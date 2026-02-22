namespace VSP__2429_7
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            labCurrPath = new Label();
            groupBox1 = new GroupBox();
            radioBtnTile = new RadioButton();
            radioBtnDetails = new RadioButton();
            radioBtnList = new RadioButton();
            radioBtnSmallIcon = new RadioButton();
            radioBtnLargeIcon = new RadioButton();
            btnBack = new Button();
            listViewFilesAndFolders = new ListView();
            imageListSmall = new ImageList(components);
            imageListLarge = new ImageList(components);
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(122, 15);
            label1.TabIndex = 0;
            label1.Text = "Текуща директория: ";
            // 
            // labCurrPath
            // 
            labCurrPath.AutoSize = true;
            labCurrPath.Location = new Point(140, 25);
            labCurrPath.Name = "labCurrPath";
            labCurrPath.Size = new Size(0, 15);
            labCurrPath.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioBtnTile);
            groupBox1.Controls.Add(radioBtnDetails);
            groupBox1.Controls.Add(radioBtnList);
            groupBox1.Controls.Add(radioBtnSmallIcon);
            groupBox1.Controls.Add(radioBtnLargeIcon);
            groupBox1.Location = new Point(510, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.RightToLeft = RightToLeft.No;
            groupBox1.Size = new Size(191, 299);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Опции";
            // 
            // radioBtnTile
            // 
            radioBtnTile.AutoSize = true;
            radioBtnTile.Location = new Point(19, 222);
            radioBtnTile.Name = "radioBtnTile";
            radioBtnTile.Size = new Size(119, 19);
            radioBtnTile.TabIndex = 4;
            radioBtnTile.Text = "Детайлен списък";
            radioBtnTile.UseVisualStyleBackColor = true;
            radioBtnTile.CheckedChanged += radioBtnTile_CheckedChanged;
            // 
            // radioBtnDetails
            // 
            radioBtnDetails.AutoSize = true;
            radioBtnDetails.Checked = true;
            radioBtnDetails.Location = new Point(19, 172);
            radioBtnDetails.Name = "radioBtnDetails";
            radioBtnDetails.Size = new Size(78, 19);
            radioBtnDetails.TabIndex = 3;
            radioBtnDetails.TabStop = true;
            radioBtnDetails.Text = "Детайлно";
            radioBtnDetails.UseVisualStyleBackColor = true;
            radioBtnDetails.CheckedChanged += radioBtnDetails_CheckedChanged;
            // 
            // radioBtnList
            // 
            radioBtnList.AutoSize = true;
            radioBtnList.Location = new Point(19, 122);
            radioBtnList.Name = "radioBtnList";
            radioBtnList.Size = new Size(66, 19);
            radioBtnList.TabIndex = 2;
            radioBtnList.Text = "Списък";
            radioBtnList.UseVisualStyleBackColor = true;
            radioBtnList.CheckedChanged += radioBtnList_CheckedChanged;
            // 
            // radioBtnSmallIcon
            // 
            radioBtnSmallIcon.AutoSize = true;
            radioBtnSmallIcon.Location = new Point(19, 72);
            radioBtnSmallIcon.Name = "radioBtnSmallIcon";
            radioBtnSmallIcon.Size = new Size(99, 19);
            radioBtnSmallIcon.TabIndex = 1;
            radioBtnSmallIcon.Text = "Малки икони";
            radioBtnSmallIcon.UseVisualStyleBackColor = true;
            radioBtnSmallIcon.CheckedChanged += radioBtnSmallIcon_CheckedChanged;
            // 
            // radioBtnLargeIcon
            // 
            radioBtnLargeIcon.AutoSize = true;
            radioBtnLargeIcon.Location = new Point(19, 22);
            radioBtnLargeIcon.Name = "radioBtnLargeIcon";
            radioBtnLargeIcon.Size = new Size(104, 19);
            radioBtnLargeIcon.TabIndex = 0;
            radioBtnLargeIcon.Text = "Големи икони";
            radioBtnLargeIcon.UseVisualStyleBackColor = true;
            radioBtnLargeIcon.CheckedChanged += radioBtnLargeIcon_CheckedChanged;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(346, 415);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 3;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // listViewFilesAndFolders
            // 
            listViewFilesAndFolders.Location = new Point(12, 64);
            listViewFilesAndFolders.Name = "listViewFilesAndFolders";
            listViewFilesAndFolders.Size = new Size(465, 299);
            listViewFilesAndFolders.TabIndex = 4;
            listViewFilesAndFolders.UseCompatibleStateImageBehavior = false;
            listViewFilesAndFolders.View = View.Details;
            listViewFilesAndFolders.ItemActivate += listViewFilesAndFolders_ItemActivate;
            // 
            // imageListSmall
            // 
            imageListSmall.ColorDepth = ColorDepth.Depth32Bit;
            imageListSmall.ImageStream = (ImageListStreamer)resources.GetObject("imageListSmall.ImageStream");
            imageListSmall.TransparentColor = Color.Transparent;
            imageListSmall.Images.SetKeyName(0, "Hopstarter-Sleek-Xp-Basic-Document-Blank.ico");
            imageListSmall.Images.SetKeyName(1, "Hopstarter-Sleek-Xp-Basic-Folder.ico");
            // 
            // imageListLarge
            // 
            imageListLarge.ColorDepth = ColorDepth.Depth32Bit;
            imageListLarge.ImageStream = (ImageListStreamer)resources.GetObject("imageListLarge.ImageStream");
            imageListLarge.TransparentColor = Color.Transparent;
            imageListLarge.Images.SetKeyName(0, "Hopstarter-Sleek-Xp-Basic-Document-Blank.ico");
            imageListLarge.Images.SetKeyName(1, "Hopstarter-Sleek-Xp-Basic-Folder.ico");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listViewFilesAndFolders);
            Controls.Add(btnBack);
            Controls.Add(groupBox1);
            Controls.Add(labCurrPath);
            Controls.Add(label1);
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "Form1";
            Text = "Изобразяване на файловете и папките";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labCurrPath;
        private GroupBox groupBox1;
        private RadioButton radioBtnTile;
        private RadioButton radioBtnDetails;
        private RadioButton radioBtnList;
        private RadioButton radioBtnSmallIcon;
        private RadioButton radioBtnLargeIcon;
        private Button btnBack;
        private ListView listViewFilesAndFolders;
        private ImageList imageListSmall;
        private ImageList imageListLarge;
    }
}

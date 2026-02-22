namespace TextEditor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            Font oldFont, newFont;
            oldFont = this.richTextBox1.SelectionFont;

            if (oldFont.Bold)
            {
                newFont = new Font(oldFont, oldFont.Style & ~FontStyle.Bold);
            }
            else
            {
                newFont = new Font(oldFont, oldFont.Style | FontStyle.Bold);
            }

            this.richTextBox1.SelectionFont = newFont;
            this.richTextBox1.Focus();
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            Font oldFont, newFont;
            oldFont = this.richTextBox1.SelectionFont;

            if (oldFont.Underline)
            {
                newFont = new Font(oldFont, oldFont.Style & ~FontStyle.Underline);
            }
            else
            {
                newFont = new Font(oldFont, oldFont.Style | FontStyle.Underline);
            }

            this.richTextBox1.SelectionFont = newFont;
            this.richTextBox1.Focus();
        }


        private void btnItalic_Click(object sender, EventArgs e)
        {
            Font oldFont, newFont;
            oldFont = this.richTextBox1.SelectionFont;

            if (oldFont.Italic)
            {
                newFont = new Font(oldFont, oldFont.Style & ~FontStyle.Italic);
            }
            else
            {
                newFont = new Font(oldFont, oldFont.Style | FontStyle.Italic);
            }

            this.richTextBox1.SelectionFont = newFont;
            this.richTextBox1.Focus();
        }


        private void btnCenter_Click(object sender, EventArgs e)
        {
            if (this.richTextBox1.SelectionAlignment == HorizontalAlignment.Center)
            {
                this.richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
            }
            else
            {
                this.richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
                this.richTextBox1.Focus();
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.LoadFile(MyFile);
                MessageBox.Show($"The File {MyFile} has been loaded successfully.");

            }
            catch (System.IO.FileNotFoundException)
            {
                MessageBox.Show($"File not found {MyFile}");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.SaveFile(MyFile);
                MessageBox.Show($"Saved to {MyFile} successfully");
            }
            catch (System.Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        private void ApplyTextSize(string textSize)
        {
            float newSize = Convert.ToSingle(textSize);
            FontFamily currentFontFamily;
            Font newFont;
            currentFontFamily = this.richTextBox1.SelectionFont.FontFamily;
            newFont = new Font(currentFontFamily, newSize);
            this.richTextBox1.SelectionFont = newFont;
        }
        private void tbSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            const int MinSize = 0;
            if ((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 13)
            {
                e.Handled = true;
            }
            else if (e.KeyChar == 13)
            {
                TextBox txt = (TextBox)sender;
                if (Convert.ToInt16(txt.Text) < MinSize)
                {
                    txt.Text = Convert.ToString(MinSize);
                }
                ApplyTextSize(txt.Text);
                e.Handled = true;
                this.richTextBox1.Focus();
            }
        }
        private void richTextBox1_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.LinkText);
        }

    }
}

using System.ComponentModel;

namespace DataEntry_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnOK.Enabled = false;
            tbAdress.Tag = false;
            tbAge.Tag = false;
            tbName.Tag = false;

            tbName.Validating += new CancelEventHandler(tbEmpty_Validating);
            tbAdress.Validating += new CancelEventHandler(tbAdress_Validating);
            tbAge.Validating += new CancelEventHandler(tbAge_Validating);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string output;
            output = $"Име: {tbName.Text}\r\n Адрес: {tbAdress.Text}\r\n Професия: {(string)(cbProgrammer.Checked ? "Програмист" : "Не е програмист.")}\r\n Пол: {(string)(this.rbMale.Checked ? "Мъж" : "Жена")} \r\n Възраст: {tbAge.Text}\r\n";
            tbResult.Text = output;
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {

            string output;
            output = "Помощна информация:\r\n\r\n";
            output += "Име = Вашето име???????????????????\r\n";
            output += "Адрес = Вашият адрес👍👍👍👍👍👍👍👍👍👍\r\n";
            output += "Професия = Маркирайте полето, ако сте програмист 👌👌👌👌👌👌👌👌👌👌\r\n";
            output += "Пол = Изберете Вашия пол\r\n ";
            output += "Възраст = Вашата възраст 🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌🙌";
            this.tbResult.Text = output;
        }

        private void tbAdress_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Length == 0)
            {
                tb.Tag = false;
                tb.BackColor = Color.Red;
            }
            else
            {
                tb.Tag = true;
                tb.BackColor = SystemColors.Window;
            }
                ValidateOK();
        }
        private void tbEmpty_Validating(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Length == 0)
            {
                tb.Tag = false;
                tb.BackColor = Color.Red;
            }
            else
            {
                tb.Tag = true;
                tb.BackColor = SystemColors.Window;
            }
            ValidateOK();
        }
        private void ValidateOK()
        {
            bool isValid = (bool)tbName.Tag && (bool)tbAdress.Tag && (bool)tbAge.Tag;
            btnOK.Enabled = isValid;
        }

        private void tbAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (((tb.Text.Length == 0) && (e.KeyChar == 48)) || ((e.KeyChar < 48) || (e.KeyChar > 57) && (e.KeyChar != 8)))
            {
                e.Handled = true;
            }
        }
        private void tbAge_Validating(object sender, CancelEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Length == 0)
            {
                tb.Tag = false;
                tb.BackColor = Color.Red;
            }
            ValidateOK();
        }

        private void tbAge_KeyUp(object sender, KeyEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Length > 0)
            {
                if (Int16.Parse(tb.Text.ToString()) < 18)
                {
                    tb.Tag = false;
                    tb.BackColor = Color.Red;
                }
                else
                {
                    tb.Tag = true;
                    tb.BackColor = SystemColors.Window;
                }
                ValidateOK();
            }
        }
            private void textBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text.Length == 0)
            {
                tb.Tag = false;
                tb.BackColor = Color.Red;
            }
            else
            {
                tb.Tag = true;
                tb.BackColor = SystemColors.Window;
                ValidateOK();
            }
           
        }
    }
    }


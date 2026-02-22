namespace TextboxSwap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void Swap(Button sender)
        {
            if (sender.Name == "topBtn")
            {
                richTextBox1.Text = textBox1.Text + topBtn.Name;
                textBox1.Clear();
            }
            else
            {
                richTextBox1.Text = textBox1.Text + botBtn.Name;
                textBox1.Clear();
            }
        }

        private void topBtn_Click(object sender, EventArgs e)
        {
            Swap((Button)sender);
            //textBox2.Text = textBox1.Text;
            //textBox1.Clear();
            //textBox2.Text += $" {topBtn.Name}";
        }

        private void botBtn_Click(object sender, EventArgs e)
        {
            Swap((Button)sender);
            //textBox2.Text = textBox1.Text;
            //textBox1.Clear();
            //textBox2.Text += $" {botBtn.Name}";
        }

       
    }
}

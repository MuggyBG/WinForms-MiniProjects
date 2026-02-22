namespace TitleSwap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEN_Click(object sender, EventArgs e)
        {
            this.Text = "ENGLAND";
        }
        private void btnBG_Click(object sender, EventArgs e)
        {
            this.Text = "Български👍";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

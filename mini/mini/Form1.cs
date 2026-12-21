namespace mini
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void i_Click(object sender, EventArgs e)
        {
            Form2 for2 = new Form2();

            for2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 for3 = new Form3();

            for3.Show();
            this.Hide();
        }
    }
}

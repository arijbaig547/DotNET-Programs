namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("UserText", "UserInput");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInput = textBox1.Text.Trim();

            if (userInput != "")
            {
                dataGridView1.Rows.Add(userInput);

                textBox1.Clear();

                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Please Add some text First");
            }
        }
    }
}

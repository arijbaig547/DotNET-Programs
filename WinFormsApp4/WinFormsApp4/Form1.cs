using System;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Columns add yahan karna zaroori hai
            dataGridView1.Columns.Add("UserName", "Name");
            dataGridView1.Columns.Add("UserAge", "Age");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userInput1 = textBox1.Text.Trim();
            string userInput2 = textBox2.Text.Trim();

            if (userInput1 != "" && userInput2 != "")
            {
                dataGridView1.Rows.Add(userInput1, userInput2);
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Please fill both fields before adding!");
            }
        }
    }
}

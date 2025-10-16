using System;
using System.Windows.Forms;

namespace OOP_Form_Task1
{
    // --- Windows Form Class (Form1) ---
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("colName", "Name");
            dataGridView1.Columns.Add("colAge", "Age");
            dataGridView1.Columns.Add("colDept", "Department");
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Do nothing (just to remove error)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userNameInput = textBox1.Text.Trim();
            string userDeptInput = textBox2.Text.Trim();
            string userAgeInput = textBox3.Text.Trim();
          

            if (userNameInput != "" && userAgeInput != "" && userDeptInput != "")
            {
                // Try converting age safely
                if (int.TryParse(userAgeInput, out int userAge))
                {
                    // Create Student object (OOP concept)
                    Student student = new Student(userNameInput, userAge, userDeptInput);

                    // Add data to grid
                    dataGridView1.Rows.Add(student.Name, student.Age, student.Department);

                    // Clear inputs
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                }
                else
                {
                    MessageBox.Show("Please enter a valid numeric value for Age.");
                }
            }
            else
            {
                MessageBox.Show("Please fill all fields.");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }

    // --- Student Class (Form ke bahar likho) ---
    public class Student
    {
        private string name;
        private int age;
        private string dept;

        // Constructor
        public Student(string name, int age, string dept)
        {
            this.name = name;
            this.age = age;
            this.dept = dept;
        }

        // Properties (Encapsulation)
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public string Department
        {
            get { return dept; }
            set { dept = value; }
        }
    }
}

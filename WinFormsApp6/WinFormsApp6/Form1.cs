using System;
using System.Windows.Forms;

namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        private BankAccount account; // BankAccount object banaya

        public Form1()
        {
            InitializeComponent();

            // Account initialize (default balance)
            account = new BankAccount("Mirza Arij", 5000);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            double amount;
            if (double.TryParse(textBox1.Text, out amount))
            {
                account.Deposit(amount);
                textBox1.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a valid number!");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            double amount;
            if (double.TryParse(textBox1.Text, out amount))
            {
                account.Withdraw(amount);
                textBox1.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a valid number!");
            }
        }
    }

    // ------------------- BankAccount CLASS -------------------
    class BankAccount
    {
        private string accountHolder;
        private double balance;

        // Constructor
        public BankAccount(string accountHolder, double balance)
        {
            this.accountHolder = accountHolder;
            this.balance = balance;
        }

        // Withdraw method
        public void Withdraw(double amount)
        {
            if (amount > balance)
            {
                MessageBox.Show("Insufficient Balance!");
            }
            else
            {
                balance -= amount;
                MessageBox.Show($"{amount} withdrawn successfully.\nRemaining Balance: {balance}");
            }
        }

        // Deposit method
        public void Deposit(double amount)
        {
            balance += amount;
            MessageBox.Show($"{amount} deposited successfully.\nNew Balance: {balance}");
        }
    }
}

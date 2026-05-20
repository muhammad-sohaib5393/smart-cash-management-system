#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartCashManagementSystem.Models;
using SmartCashManagementSystem.Database;

namespace SmartCashManagementSystem.Forms
{
    public class BalanceForm : Form
    {
        private int currentUserId;
        private Label lblWelcome;
        
        private Panel pnlSavings;
        private Label lblSavingsTitle;
        private Label lblSavingsAmount;

        private Panel pnlExpenses;
        private Label lblExpensesTitle;
        private Label lblExpensesAmount;

        private Panel pnlNetBalance;
        private Label lblNetBalanceTitle;
        private Label lblNetBalanceAmount;

        private Button btnAddRecord;
        private Button btnViewDetails;
        private Button btnLogout;

        public BalanceForm(int userId)
        {
            currentUserId = userId;
            InitializeComponents();
            LoadUserData();
        }

        private void InitializeComponents()
        {
            this.Text = "e-Khata - Dashboard";
            this.Size = new Size(420, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250); // Premium neutral background

            lblWelcome = new Label
            {
                Text = "Welcome, User!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                Size = new Size(360, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Card 1: Savings Panel
            pnlSavings = new Panel
            {
                Location = new Point(30, 65),
                Size = new Size(345, 80),
                BackColor = Color.FromArgb(230, 247, 237) // Very soft green background
            };
            
            lblSavingsTitle = new Label
            {
                Text = "TOTAL SAVINGS",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50), // Forest green
                Location = new Point(15, 12),
                AutoSize = true
            };
            
            lblSavingsAmount = new Label
            {
                Text = "$0.00",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                Location = new Point(12, 33),
                Size = new Size(320, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlSavings.Controls.Add(lblSavingsTitle);
            pnlSavings.Controls.Add(lblSavingsAmount);

            // Card 2: Expenses Panel
            pnlExpenses = new Panel
            {
                Location = new Point(30, 160),
                Size = new Size(345, 80),
                BackColor = Color.FromArgb(253, 237, 237) // Very soft red background
            };

            lblExpensesTitle = new Label
            {
                Text = "TOTAL EXPENSES",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40), // Crimson red
                Location = new Point(15, 12),
                AutoSize = true
            };

            lblExpensesAmount = new Label
            {
                Text = "$0.00",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(12, 33),
                Size = new Size(320, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlExpenses.Controls.Add(lblExpensesTitle);
            pnlExpenses.Controls.Add(lblExpensesAmount);

            // Card 3: Net Balance Panel
            pnlNetBalance = new Panel
            {
                Location = new Point(30, 255),
                Size = new Size(345, 80),
                BackColor = Color.FromArgb(231, 242, 248) // Very soft blue background
            };

            lblNetBalanceTitle = new Label
            {
                Text = "NET WALLET BALANCE",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192), // Deep cobalt blue
                Location = new Point(15, 12),
                AutoSize = true
            };

            lblNetBalanceAmount = new Label
            {
                Text = "$0.00",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192),
                Location = new Point(12, 33),
                Size = new Size(320, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlNetBalance.Controls.Add(lblNetBalanceTitle);
            pnlNetBalance.Controls.Add(lblNetBalanceAmount);

            // Add Record Button
            btnAddRecord = new Button
            {
                Text = "+ RECORD SAVING / EXPENSE",
                Location = new Point(30, 350),
                Width = 345,
                Height = 45,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(44, 62, 80), // Deep slate gray
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddRecord.FlatAppearance.BorderSize = 0;
            btnAddRecord.Click += BtnAddRecord_Click;

            // View Details Button
            btnViewDetails = new Button
            {
                Text = "VIEW DETAILS HISTORY 📋",
                Location = new Point(30, 405),
                Width = 345,
                Height = 45,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 73, 94), // Cool slate blue
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.Click += BtnViewDetails_Click;

            // Logout Button
            btnLogout = new Button
            {
                Text = "LOGOUT",
                Location = new Point(30, 460),
                Width = 345,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(149, 165, 166), // Muted neutral gray
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            // Add all controls to form
            this.Controls.Add(lblWelcome);
            this.Controls.Add(pnlSavings);
            this.Controls.Add(pnlExpenses);
            this.Controls.Add(pnlNetBalance);
            this.Controls.Add(btnAddRecord);
            this.Controls.Add(btnViewDetails);
            this.Controls.Add(btnLogout);
        }

        private void LoadUserData()
        {
            User user = DatabaseHelper.GetUserById(currentUserId);
            if (user != null)
            {
                lblWelcome.Text = $"Welcome, {user.Name}! 👋";
                lblSavingsAmount.Text = $"${user.Savings:N2}";
                lblExpensesAmount.Text = $"${user.Expenses:N2}";
                
                decimal netBalance = user.Savings - user.Expenses;
                lblNetBalanceAmount.Text = $"${netBalance:N2}";

                // Make net balance red if negative, green/blue otherwise
                if (netBalance < 0)
                {
                    lblNetBalanceAmount.ForeColor = Color.FromArgb(198, 40, 40);
                }
                else
                {
                    lblNetBalanceAmount.ForeColor = Color.FromArgb(21, 101, 192);
                }
            }
        }

        private void BtnAddRecord_Click(object sender, EventArgs e)
        {
            TransactionForm transactionForm = new TransactionForm(currentUserId);
            this.Hide();
            transactionForm.ShowDialog();
            this.Show();
            
            // Reload user data after recording
            LoadUserData();
        }

        private void BtnViewDetails_Click(object sender, EventArgs e)
        {
            TransactionHistoryForm historyForm = new TransactionHistoryForm(currentUserId);
            this.Hide();
            historyForm.ShowDialog();
            this.Show();
            
            // Reload user data just in case
            LoadUserData();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

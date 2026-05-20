#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartCashManagementSystem.Database;

namespace SmartCashManagementSystem.Forms
{
    public class TransactionForm : Form
    {
        private int currentUserId;
        private Label lblTitle;
        private Label lblType;
        private RadioButton rdbSaving;
        private RadioButton rdbExpense;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnCancel;

        public TransactionForm(int userId)
        {
            currentUserId = userId;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "e-Khata - Record Finance";
            this.Size = new Size(380, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 247, 246);

            lblTitle = new Label
            {
                Text = "Record Saving / Expense",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 70, 83),
                Location = new Point(30, 20),
                Size = new Size(320, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblType = new Label
            {
                Text = "Transaction Type",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 70),
                Size = new Size(300, 20)
            };

            rdbSaving = new RadioButton
            {
                Text = "Saving (+)",
                Location = new Point(50, 90),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50), // Forest Green
                Width = 110,
                Checked = true
            };

            rdbExpense = new RadioButton
            {
                Text = "Expense (-)",
                Location = new Point(180, 90),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40), // Crimson Red
                Width = 110
            };

            lblAmount = new Label
            {
                Text = "Enter Amount ($)",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 130),
                Size = new Size(300, 20)
            };

            txtAmount = new TextBox
            {
                Location = new Point(40, 150),
                Width = 280,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblDescription = new Label
            {
                Text = "Record Note (e.g. Household, Departmental Store)",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 195),
                Size = new Size(300, 20)
            };

            txtDescription = new TextBox
            {
                Location = new Point(40, 215),
                Width = 280,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSave = new Button
            {
                Text = "SAVE RECORD",
                Location = new Point(40, 275),
                Width = 135,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(38, 166, 154), // Teal
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(185, 275),
                Width = 135,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60), // Crimson Coral
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            // Add to Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblType);
            this.Controls.Add(rdbSaving);
            this.Controls.Add(rdbExpense);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(lblDescription);
            this.Controls.Add(txtDescription);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAmount.Text))
            {
                MessageBox.Show("Please enter an amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid positive amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = rdbSaving.Checked ? "Saving" : "Expense";
            string description = txtDescription.Text.Trim();
            if (string.IsNullOrEmpty(description))
            {
                description = type + " Entry";
            }

            try
            {
                DatabaseHelper.AddTransaction(currentUserId, type, amount, description);
                MessageBox.Show($"{type} of ${amount:N2} ({description}) recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

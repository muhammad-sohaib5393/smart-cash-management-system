#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartCashManagementSystem.Database;

namespace SmartCashManagementSystem.Forms
{
    public class TransactionHistoryForm : Form
    {
        private int currentUserId;
        private Label lblTitle;
        private DataGridView dgvTransactions;
        private Button btnBack;

        public TransactionHistoryForm(int userId)
        {
            currentUserId = userId;
            InitializeComponents();
            LoadTransactions();
        }

        private void InitializeComponents()
        {
            this.Text = "e-Khata - Details Ledger";
            this.Size = new Size(600, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            lblTitle = new Label
            {
                Text = "Details History Ledger",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 70, 83),
                Location = new Point(20, 20),
                Size = new Size(540, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Custom styled DataGridView
            dgvTransactions = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(540, 290),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(230, 235, 240),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Header Style
            dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTransactions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTransactions.EnableHeadersVisualStyles = false;
            dgvTransactions.ColumnHeadersHeight = 35;

            // Row style
            dgvTransactions.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvTransactions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 73, 94);
            dgvTransactions.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTransactions.RowTemplate.Height = 28;

            // Add columns manually to ensure gorgeous, readable headers
            dgvTransactions.AutoGenerateColumns = false;
            
            var colDate = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Timestamp",
                HeaderText = "Date & Time",
                FillWeight = 30
            };
            colDate.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            var colType = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Type",
                HeaderText = "Type",
                FillWeight = 18
            };

            var colAmount = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Amount",
                HeaderText = "Amount ($)",
                FillWeight = 22
            };
            colAmount.DefaultCellStyle.Format = "N2";
            colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colDesc = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                HeaderText = "Record Notes",
                FillWeight = 30
            };

            dgvTransactions.Columns.Add(colDate);
            dgvTransactions.Columns.Add(colType);
            dgvTransactions.Columns.Add(colAmount);
            dgvTransactions.Columns.Add(colDesc);

            // Back button
            btnBack = new Button
            {
                Text = "BACK TO DASHBOARD",
                Location = new Point(200, 380),
                Width = 200,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(149, 165, 166), // Muted neutral gray
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += BtnBack_Click;

            // Add controls to form
            this.Controls.Add(lblTitle);
            this.Controls.Add(dgvTransactions);
            this.Controls.Add(btnBack);
        }

        private void LoadTransactions()
        {
            try
            {
                var transactions = DatabaseHelper.GetTransactions(currentUserId);
                dgvTransactions.DataSource = transactions;

                // Color cell values dynamically (Green for saving, Red for expense)
                dgvTransactions.CellFormatting += (sender, e) =>
                {
                    if (e.ColumnIndex == 1 && e.Value != null) // Type column
                    {
                        string val = e.Value.ToString();
                        if (val == "Saving")
                        {
                            e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);
                            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                        }
                        else
                        {
                            e.CellStyle.ForeColor = Color.FromArgb(198, 40, 40);
                            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                        }
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load details ledger: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

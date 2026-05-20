#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartCashManagementSystem.Database;

namespace SmartCashManagementSystem.Forms
{
    public class SignupForm : Form
    {
        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnSignup;
        private Button btnCancel;

        public SignupForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "e-Khata - Register";
            this.Size = new Size(380, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 247, 246);

            lblTitle = new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 70, 83),
                Location = new Point(40, 20),
                Size = new Size(300, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblName = new Label
            {
                Text = "Full Name",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 80),
                Size = new Size(300, 20)
            };

            txtName = new TextBox
            {
                Location = new Point(40, 102),
                Width = 280,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 145),
                Size = new Size(300, 20)
            };

            txtUsername = new TextBox
            {
                Location = new Point(40, 167),
                Width = 280,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 210),
                Size = new Size(300, 20)
            };

            txtPassword = new TextBox
            {
                Location = new Point(40, 232),
                Width = 280,
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSignup = new Button
            {
                Text = "REGISTER",
                Location = new Point(40, 295),
                Width = 135,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113), // Emerald Green
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSignup.FlatAppearance.BorderSize = 0;
            btnSignup.Click += BtnSignup_Click;

            btnCancel = new Button
            {
                Text = "CANCEL",
                Location = new Point(185, 295),
                Width = 135,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60), // Coral Red
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnSignup);
            this.Controls.Add(btnCancel);
        }

        private void BtnSignup_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = DatabaseHelper.RegisterUser(name, username, password);
            if (success)
            {
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration failed. Username might already be taken.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

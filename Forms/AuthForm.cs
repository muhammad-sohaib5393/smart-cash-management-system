#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using SmartCashManagementSystem.Database;

namespace SmartCashManagementSystem.Forms
{
    public class AuthForm : Form
    {
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnSignup;

        public AuthForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "e-Khata - Welcome";
            this.Size = new Size(380, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 247, 246); // Beautiful light gray-green background

            lblTitle = new Label
            {
                Text = "e-Khata Ledger",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 70, 83), // Slate teal
                Location = new Point(40, 25),
                Size = new Size(300, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 120),
                Location = new Point(40, 90),
                Size = new Size(300, 20)
            };

            txtUsername = new TextBox
            {
                Location = new Point(40, 112),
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
                Location = new Point(40, 155),
                Size = new Size(300, 20)
            };

            txtPassword = new TextBox
            {
                Location = new Point(40, 177),
                Width = 280,
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(40, 230),
                Width = 135,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(38, 166, 154), // Teal
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            btnSignup = new Button
            {
                Text = "SIGN UP",
                Location = new Point(185, 230),
                Width = 135,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185), // Soft Blue
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSignup.FlatAppearance.BorderSize = 0;
            btnSignup.Click += BtnSignup_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnSignup);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in both fields.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DatabaseHelper.Login(username, password);
            if (user != null)
            {
                MessageBox.Show($"Welcome back, {user.Name}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                BalanceForm balanceForm = new BalanceForm(user.Id);
                this.Hide();
                balanceForm.ShowDialog();
                this.Show();

                txtUsername.Text = "";
                txtPassword.Text = "";
            }
            else
            {
                MessageBox.Show("Invalid credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSignup_Click(object sender, EventArgs e)
        {
            SignupForm signupForm = new SignupForm();
            signupForm.ShowDialog();
        }
    }
}

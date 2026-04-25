using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class LoginPage : Form
    {
        // Store registered users (in a real app, use database)
        public static Dictionary<string, UserInfo> registeredUsers = new Dictionary<string, UserInfo>();

        public class UserInfo
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string UserRole { get; set; }
        }

        public LoginPage()
        {
            InitializeComponent();
        }

        private void SigninButton_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();
            string password = textBoxPass.Text;

            // Basic validation
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Check if user exists in registered users
            if (registeredUsers.ContainsKey(email))
            {
                UserInfo user = registeredUsers[email];
                if (user.Password == password)
                {
                    // Login successful
                    MessageBox.Show($"Hello, {user.FullName}!",
                                    "Login Successful",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Navigate based on user role
                    if (user.UserRole == "Buyer/Renter")
                    {
                        this.Hide();
                        CustomerDashboardForm customerDash = new CustomerDashboardForm();
                        customerDash.Show();
                    }
                    else if (user.UserRole == "Agent/Owner")
                    {
                        this.Hide();
                        OwnerDashBoard ownerDash = new OwnerDashBoard();
                        ownerDash.Show();
                        
                    }
                    else
                    {
                        MessageBox.Show("Invalid user role.",
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Incorrect password. Please try again.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Email not found. Please sign up first.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        // Show/Hide Password Toggle
        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            // Toggle password visibility
            if (textBoxPass.UseSystemPasswordChar)
            {
                textBoxPass.UseSystemPasswordChar = false;
                btnShowPassword.Text = "🙈";
            }
            else
            {
                textBoxPass.UseSystemPasswordChar = true;
                btnShowPassword.Text = "👁";
            }
        }

        // Navigate to Sign Up Form
        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Navigate to Sign Up form
            this.Hide();
            SignUp signUp = new SignUp();
            signUp.ShowDialog();
            this.Show();
        }

        private void LoginPage_Load(object sender, EventArgs e)
        {

        }
    }
}
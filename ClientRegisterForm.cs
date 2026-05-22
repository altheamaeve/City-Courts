using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace City_Courts
{
    public partial class ClientRegisterForm : Form
    {
        public ClientRegisterForm()
        {
            InitializeComponent();
        }
        private void SetRoundedRegion(Control control, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);

            path.CloseAllFigures();
            control.Region = new Region(path);
        }
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            SetRoundedRegion(guna2Panel1, 45);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // 1. Empty fields check
            if (username == "" || password == "" || confirmPassword == "")
            {
                lblMessage.Text = "Please fill in all fields.";
                return;
            }

            // 2. Password match check
            if (password != confirmPassword)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            UserManager userManager = new UserManager();

            // 3. Try to register
            bool success = userManager.Register(username, password, "Client");

            if (success)
            {
                ModernConfirmDialog.ShowMessage(this, "Registration", "Registration successful.");
                Close();
            }
            else
            {
                lblMessage.Text = "Username already exists.";
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}

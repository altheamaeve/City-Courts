using System;
using System.Windows.Forms;

namespace City_Courts
{
    public partial class AdminRegisterForm : Form
    {
        public AdminRegisterForm()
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
            control.Region = new System.Drawing.Region(path);
        }

        private void AdminRegisterForm_Load(object sender, EventArgs e)
        {
            SetRoundedRegion(guna2Panel1, 45);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (username == "" || password == "" || confirmPassword == "")
            {
                lblMessage.Text = "Please fill in all fields.";
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            UserManager userManager = new UserManager();
            bool success = userManager.Register(username, password, "Admin");

            if (!success)
            {
                lblMessage.Text = "Username already exists.";
                return;
            }

            ModernConfirmDialog.ShowMessage(this, "Registration", "Admin registration successful.");
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

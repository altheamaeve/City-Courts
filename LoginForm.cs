namespace City_Courts
{
    public partial class LoginForm : Form
    {
        public LoginForm()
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

        private void LoginForm_Load(object sender, EventArgs e)
        {
            SetRoundedRegion(guna2Panel1, 45);

        }

        public void PrepareForLogout(string username)
        {
            txtUsername.Text = username;
            txtPassword.Clear();
            lblMessage.Text = string.Empty;
            Show();
            WindowState = FormWindowState.Normal;
            BringToFront();
            Activate();
            txtPassword.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            UserManager userManager = new UserManager();

            var result = userManager.Login(txtUsername.Text, txtPassword.Text);

            if (result.success)
            {
                MainForm mainForm = new MainForm(result.userID, result.role, txtUsername.Text.Trim());
                mainForm.Show();
                Hide();
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bool registerAsAdmin = ModernConfirmDialog.ShowConfirmation(
                this,
                "Choose Account Type",
                "Register as a court owner/admin?\r\n\r\nChoose Client if you are booking courts.",
                "Admin",
                "Client");

            Form registerForm = registerAsAdmin
                ? new AdminRegisterForm()
                : new ClientRegisterForm();

            registerForm.ShowDialog(this);
        }

        private void panelcard1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

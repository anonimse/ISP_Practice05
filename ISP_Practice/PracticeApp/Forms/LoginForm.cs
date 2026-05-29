using PracticeApp.Data;
using PracticeApp.Models;
using PracticeApp.Services;

namespace PracticeApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly CaptchaService _captcha = new CaptchaService();
        private readonly AuthService _authService = new AuthService(new UserRepository());

        public User? CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            lblCaptcha.Text = _captcha.Generate();
            txtCaptcha.Clear();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_captcha.Validate(txtCaptcha.Text))
                {
                    lblCaptcha.Text = _captcha.Generate();
                    txtCaptcha.Clear();
                    MessageBox.Show("CAPTCHA введена неверно.", "Ошибка", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CurrentUser = _authService.Login(txtLogin.Text.Trim(), txtPassword.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblCaptcha.Text = _captcha.Generate();
                txtCaptcha.Clear();
                MessageBox.Show(ex.Message, "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var form = new RegisterForm();
            form.ShowDialog();
        }
    }
}

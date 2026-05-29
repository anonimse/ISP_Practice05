using PracticeApp.Data;

namespace PracticeApp.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository _users = new UserRepository();

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (login.Length < 4)
            {
                MessageBox.Show("Логин должен содержать не менее 4 символов.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_users.LoginExists(login))
            {
                MessageBox.Show("Такой логин уже занят.", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            const int defaultUserRoleId = 3;
            _users.CreateUser(login, password, fullName, defaultUserRoleId);
            MessageBox.Show("Пользователь зарегистрирован.", "Успех", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}

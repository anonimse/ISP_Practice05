using PracticeApp.Models;

namespace PracticeApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            ConfigureMenu();
        }

        private void ConfigureMenu()
        {
            lblWelcome.Text = $"Добро пожаловать, {_currentUser.FullName}!";
            lblRole.Text = $"Роль: {_currentUser.RoleName}";

            // Настройка видимости меню по ролям
            if (_currentUser.RoleName == "admin")
            {
                // Админ видит всё
                btnClients.Visible = true;
                btnTariffs.Visible = true;
                btnServices.Visible = true;
                btnLoginAttempts.Visible = true;
            }
            else if (_currentUser.RoleName == "operator")
            {
                // Оператор работает с клиентами и услугами
                btnClients.Visible = true;
                btnTariffs.Visible = true;
                btnServices.Visible = true;
                btnLoginAttempts.Visible = false;
            }
            else
            {
                // Обычный пользователь видит только тарифы
                btnClients.Visible = false;
                btnTariffs.Visible = true;
                btnServices.Visible = false;
                btnLoginAttempts.Visible = false;
            }
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            var form = new ClientsForm();
            form.ShowDialog();
        }

        private void btnTariffs_Click(object sender, EventArgs e)
        {
            var form = new TariffsForm();
            form.ShowDialog();
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            var form = new ServicesForm();
            form.ShowDialog();
        }

        private void btnLoginAttempts_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция просмотра журнала входов", "Информация");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

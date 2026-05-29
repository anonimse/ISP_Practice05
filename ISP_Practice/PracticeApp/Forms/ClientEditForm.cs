using PracticeApp.Data;
using PracticeApp.Models;

namespace PracticeApp.Forms
{
    public partial class ClientEditForm : Form
    {
        private readonly ClientRepository _repository = new ClientRepository();
        private readonly Client? _client;

        public ClientEditForm(Client? client = null)
        {
            InitializeComponent();
            _client = client;

            if (_client != null)
            {
                Text = "Редактирование клиента";
                txtFullName.Text = _client.FullName;
                txtAddress.Text = _client.Address;
                txtPhone.Text = _client.Phone;
                txtEmail.Text = _client.Email;
                txtContractNumber.Text = _client.ContractNumber;
                dtpContractDate.Value = _client.ContractDate;
                chkIsActive.Checked = _client.IsActive;
            }
            else
            {
                Text = "Добавление клиента";
                dtpContractDate.Value = DateTime.Now;
                chkIsActive.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Введите адрес.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContractNumber.Text))
            {
                MessageBox.Show("Введите номер договора.", "Ошибка");
                return;
            }

            var client = _client ?? new Client();
            client.FullName = txtFullName.Text.Trim();
            client.Address = txtAddress.Text.Trim();
            client.Phone = txtPhone.Text.Trim();
            client.Email = txtEmail.Text.Trim();
            client.ContractNumber = txtContractNumber.Text.Trim();
            client.ContractDate = dtpContractDate.Value;
            client.IsActive = chkIsActive.Checked;

            if (_client == null)
            {
                _repository.Add(client);
            }
            else
            {
                _repository.Update(client);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

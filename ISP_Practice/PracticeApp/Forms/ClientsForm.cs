using PracticeApp.Data;
using PracticeApp.Models;

namespace PracticeApp.Forms
{
    public partial class ClientsForm : Form
    {
        private readonly ClientRepository _repository = new ClientRepository();

        public ClientsForm()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            var clients = _repository.GetAll(txtSearch.Text);
            dgvClients.DataSource = clients;
            
            dgvClients.Columns["Id"].Visible = false;
            dgvClients.Columns["FullName"].HeaderText = "ФИО";
            dgvClients.Columns["Address"].HeaderText = "Адрес";
            dgvClients.Columns["Phone"].HeaderText = "Телефон";
            dgvClients.Columns["Email"].HeaderText = "Email";
            dgvClients.Columns["ContractNumber"].HeaderText = "№ договора";
            dgvClients.Columns["ContractDate"].HeaderText = "Дата договора";
            dgvClients.Columns["IsActive"].HeaderText = "Активен";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new ClientEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is not Client selected)
            {
                MessageBox.Show("Выберите клиента.", "Внимание");
                return;
            }

            var form = new ClientEditForm(selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is not Client selected)
            {
                MessageBox.Show("Выберите клиента.", "Внимание");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить клиента {selected.FullName}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _repository.Delete(selected.Id);
                LoadClients();
            }
        }
    }
}

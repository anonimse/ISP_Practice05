using PracticeApp.Data;

namespace PracticeApp.Forms
{
    public partial class ServicesForm : Form
    {
        private readonly ServiceRepository _repository = new ServiceRepository();

        public ServicesForm()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices()
        {
            var services = _repository.GetAll(txtSearch.Text);
            dgvServices.DataSource = services;
            
            dgvServices.Columns["Id"].Visible = false;
            dgvServices.Columns["ClientId"].Visible = false;
            dgvServices.Columns["TariffPlanId"].Visible = false;
            dgvServices.Columns["ClientName"].HeaderText = "Клиент";
            dgvServices.Columns["TariffPlanName"].HeaderText = "Тариф";
            dgvServices.Columns["ConnectionDate"].HeaderText = "Дата подключения";
            dgvServices.Columns["DisconnectionDate"].HeaderText = "Дата отключения";
            dgvServices.Columns["IsActive"].HeaderText = "Активна";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadServices();
        }
    }
}

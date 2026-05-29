using PracticeApp.Data;

namespace PracticeApp.Forms
{
    public partial class TariffsForm : Form
    {
        private readonly TariffPlanRepository _repository = new TariffPlanRepository();

        public TariffsForm()
        {
            InitializeComponent();
            LoadTariffs();
        }

        private void LoadTariffs()
        {
            var tariffs = _repository.GetAll(txtSearch.Text);
            dgvTariffs.DataSource = tariffs;
            
            dgvTariffs.Columns["Id"].Visible = false;
            dgvTariffs.Columns["Name"].HeaderText = "Название";
            dgvTariffs.Columns["Description"].HeaderText = "Описание";
            dgvTariffs.Columns["Speed"].HeaderText = "Скорость (Мбит/с)";
            dgvTariffs.Columns["Price"].HeaderText = "Цена (руб/мес)";
            dgvTariffs.Columns["IsActive"].HeaderText = "Активен";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadTariffs();
        }
    }
}

namespace PracticeApp.Forms
{
    partial class TariffsForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvTariffs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.dgvTariffs = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTariffs)).BeginInit();
            this.SuspendLayout();
            
            // txtSearch
            this.txtSearch.Location = new Point(20, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Поиск по названию...";
            this.txtSearch.Size = new Size(600, 23);
            this.txtSearch.TabIndex = 0;
            
            // btnSearch
            this.btnSearch.Location = new Point(630, 19);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(100, 25);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Поиск";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);
            
            // dgvTariffs
            this.dgvTariffs.AllowUserToAddRows = false;
            this.dgvTariffs.AllowUserToDeleteRows = false;
            this.dgvTariffs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTariffs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTariffs.Location = new Point(20, 60);
            this.dgvTariffs.Name = "dgvTariffs";
            this.dgvTariffs.ReadOnly = true;
            this.dgvTariffs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTariffs.Size = new Size(760, 400);
            this.dgvTariffs.TabIndex = 2;
            
            // TariffsForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 480);
            this.Controls.Add(this.dgvTariffs);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Name = "TariffsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Тарифные планы - ИС Интернет-провайдер";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTariffs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

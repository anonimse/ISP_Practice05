namespace PracticeApp.Forms
{
    partial class ServicesForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvServices;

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
            this.dgvServices = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.SuspendLayout();
            
            // txtSearch
            this.txtSearch.Location = new Point(20, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Поиск по клиенту или тарифу...";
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
            
            // dgvServices
            this.dgvServices.AllowUserToAddRows = false;
            this.dgvServices.AllowUserToDeleteRows = false;
            this.dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServices.Location = new Point(20, 60);
            this.dgvServices.Name = "dgvServices";
            this.dgvServices.ReadOnly = true;
            this.dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvServices.Size = new Size(960, 400);
            this.dgvServices.TabIndex = 2;
            
            // ServicesForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 480);
            this.Controls.Add(this.dgvServices);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Name = "ServicesForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Подключенные услуги - ИС Интернет-провайдер";
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

namespace PracticeApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcome;
        private Label lblRole;
        private Button btnClients;
        private Button btnTariffs;
        private Button btnServices;
        private Button btnLoginAttempts;
        private Button btnExit;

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
            this.lblWelcome = new Label();
            this.lblRole = new Label();
            this.btnClients = new Button();
            this.btnTariffs = new Button();
            this.btnServices = new Button();
            this.btnLoginAttempts = new Button();
            this.btnExit = new Button();
            this.SuspendLayout();
            
            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblWelcome.Location = new Point(30, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(200, 25);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Добро пожаловать!";
            
            // lblRole
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new Font("Segoe UI", 10F);
            this.lblRole.ForeColor = Color.Gray;
            this.lblRole.Location = new Point(30, 60);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new Size(80, 19);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Роль: user";
            
            // btnClients
            this.btnClients.BackColor = Color.FromArgb(0, 120, 215);
            this.btnClients.FlatStyle = FlatStyle.Flat;
            this.btnClients.ForeColor = Color.White;
            this.btnClients.Location = new Point(30, 110);
            this.btnClients.Name = "btnClients";
            this.btnClients.Size = new Size(340, 50);
            this.btnClients.TabIndex = 2;
            this.btnClients.Text = "📋 Клиенты (абоненты)";
            this.btnClients.UseVisualStyleBackColor = false;
            this.btnClients.Click += new EventHandler(this.btnClients_Click);
            
            // btnTariffs
            this.btnTariffs.BackColor = Color.FromArgb(0, 120, 215);
            this.btnTariffs.FlatStyle = FlatStyle.Flat;
            this.btnTariffs.ForeColor = Color.White;
            this.btnTariffs.Location = new Point(30, 170);
            this.btnTariffs.Name = "btnTariffs";
            this.btnTariffs.Size = new Size(340, 50);
            this.btnTariffs.TabIndex = 3;
            this.btnTariffs.Text = "💰 Тарифные планы";
            this.btnTariffs.UseVisualStyleBackColor = false;
            this.btnTariffs.Click += new EventHandler(this.btnTariffs_Click);
            
            // btnServices
            this.btnServices.BackColor = Color.FromArgb(0, 120, 215);
            this.btnServices.FlatStyle = FlatStyle.Flat;
            this.btnServices.ForeColor = Color.White;
            this.btnServices.Location = new Point(30, 230);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new Size(340, 50);
            this.btnServices.TabIndex = 4;
            this.btnServices.Text = "🔌 Подключенные услуги";
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.Click += new EventHandler(this.btnServices_Click);
            
            // btnLoginAttempts
            this.btnLoginAttempts.BackColor = Color.FromArgb(0, 120, 215);
            this.btnLoginAttempts.FlatStyle = FlatStyle.Flat;
            this.btnLoginAttempts.ForeColor = Color.White;
            this.btnLoginAttempts.Location = new Point(30, 290);
            this.btnLoginAttempts.Name = "btnLoginAttempts";
            this.btnLoginAttempts.Size = new Size(340, 50);
            this.btnLoginAttempts.TabIndex = 5;
            this.btnLoginAttempts.Text = "📊 Журнал входов";
            this.btnLoginAttempts.UseVisualStyleBackColor = false;
            this.btnLoginAttempts.Click += new EventHandler(this.btnLoginAttempts_Click);
            
            // btnExit
            this.btnExit.Location = new Point(30, 360);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new Size(340, 40);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new EventHandler(this.btnExit_Click);
            
            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 430);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLoginAttempts);
            this.Controls.Add(this.btnServices);
            this.Controls.Add(this.btnTariffs);
            this.Controls.Add(this.btnClients);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Главное меню - ИС Интернет-провайдер";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

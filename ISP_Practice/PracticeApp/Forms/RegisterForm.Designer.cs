namespace PracticeApp.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblFullNameLabel;
        private TextBox txtFullName;
        private Label lblLoginLabel;
        private TextBox txtLogin;
        private Label lblPasswordLabel;
        private TextBox txtPassword;
        private Label lblConfirmPasswordLabel;
        private TextBox txtConfirmPassword;
        private Button btnCreateAccount;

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
            this.lblTitle = new Label();
            this.lblFullNameLabel = new Label();
            this.txtFullName = new TextBox();
            this.lblLoginLabel = new Label();
            this.txtLogin = new TextBox();
            this.lblPasswordLabel = new Label();
            this.txtPassword = new TextBox();
            this.lblConfirmPasswordLabel = new Label();
            this.txtConfirmPassword = new TextBox();
            this.btnCreateAccount = new Button();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(110, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(180, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Регистрация";
            
            // lblFullNameLabel
            this.lblFullNameLabel.AutoSize = true;
            this.lblFullNameLabel.Location = new Point(30, 70);
            this.lblFullNameLabel.Name = "lblFullNameLabel";
            this.lblFullNameLabel.Size = new Size(37, 15);
            this.lblFullNameLabel.TabIndex = 1;
            this.lblFullNameLabel.Text = "ФИО:";
            
            // txtFullName
            this.txtFullName.Location = new Point(30, 90);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new Size(340, 23);
            this.txtFullName.TabIndex = 2;
            
            // lblLoginLabel
            this.lblLoginLabel.AutoSize = true;
            this.lblLoginLabel.Location = new Point(30, 125);
            this.lblLoginLabel.Name = "lblLoginLabel";
            this.lblLoginLabel.Size = new Size(44, 15);
            this.lblLoginLabel.TabIndex = 3;
            this.lblLoginLabel.Text = "Логин:";
            
            // txtLogin
            this.txtLogin.Location = new Point(30, 145);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new Size(340, 23);
            this.txtLogin.TabIndex = 4;
            
            // lblPasswordLabel
            this.lblPasswordLabel.AutoSize = true;
            this.lblPasswordLabel.Location = new Point(30, 180);
            this.lblPasswordLabel.Name = "lblPasswordLabel";
            this.lblPasswordLabel.Size = new Size(52, 15);
            this.lblPasswordLabel.TabIndex = 5;
            this.lblPasswordLabel.Text = "Пароль:";
            
            // txtPassword
            this.txtPassword.Location = new Point(30, 200);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new Size(340, 23);
            this.txtPassword.TabIndex = 6;
            
            // lblConfirmPasswordLabel
            this.lblConfirmPasswordLabel.AutoSize = true;
            this.lblConfirmPasswordLabel.Location = new Point(30, 235);
            this.lblConfirmPasswordLabel.Name = "lblConfirmPasswordLabel";
            this.lblConfirmPasswordLabel.Size = new Size(119, 15);
            this.lblConfirmPasswordLabel.TabIndex = 7;
            this.lblConfirmPasswordLabel.Text = "Подтвердите пароль:";
            
            // txtConfirmPassword
            this.txtConfirmPassword.Location = new Point(30, 255);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.Size = new Size(340, 23);
            this.txtConfirmPassword.TabIndex = 8;
            
            // btnCreateAccount
            this.btnCreateAccount.BackColor = Color.FromArgb(0, 120, 215);
            this.btnCreateAccount.FlatStyle = FlatStyle.Flat;
            this.btnCreateAccount.ForeColor = Color.White;
            this.btnCreateAccount.Location = new Point(30, 300);
            this.btnCreateAccount.Name = "btnCreateAccount";
            this.btnCreateAccount.Size = new Size(340, 36);
            this.btnCreateAccount.TabIndex = 9;
            this.btnCreateAccount.Text = "Создать аккаунт";
            this.btnCreateAccount.UseVisualStyleBackColor = false;
            this.btnCreateAccount.Click += new EventHandler(this.btnCreateAccount_Click);
            
            // RegisterForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 360);
            this.Controls.Add(this.btnCreateAccount);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.lblConfirmPasswordLabel);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPasswordLabel);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLoginLabel);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullNameLabel);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Регистрация - ИС Интернет-провайдер";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

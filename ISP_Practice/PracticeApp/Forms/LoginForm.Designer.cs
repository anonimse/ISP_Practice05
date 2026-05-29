namespace PracticeApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblLoginLabel;
        private TextBox txtLogin;
        private Label lblPasswordLabel;
        private TextBox txtPassword;
        private Label lblCaptchaLabel;
        private Label lblCaptcha;
        private TextBox txtCaptcha;
        private Button btnLogin;
        private Button btnRegister;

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
            this.lblLoginLabel = new Label();
            this.txtLogin = new TextBox();
            this.lblPasswordLabel = new Label();
            this.txtPassword = new TextBox();
            this.lblCaptchaLabel = new Label();
            this.lblCaptcha = new Label();
            this.txtCaptcha = new TextBox();
            this.btnLogin = new Button();
            this.btnRegister = new Button();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(120, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(160, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Вход в систему";
            
            // lblLoginLabel
            this.lblLoginLabel.AutoSize = true;
            this.lblLoginLabel.Location = new Point(30, 70);
            this.lblLoginLabel.Name = "lblLoginLabel";
            this.lblLoginLabel.Size = new Size(44, 15);
            this.lblLoginLabel.TabIndex = 1;
            this.lblLoginLabel.Text = "Логин:";
            
            // txtLogin
            this.txtLogin.Location = new Point(30, 90);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new Size(340, 23);
            this.txtLogin.TabIndex = 2;
            
            // lblPasswordLabel
            this.lblPasswordLabel.AutoSize = true;
            this.lblPasswordLabel.Location = new Point(30, 125);
            this.lblPasswordLabel.Name = "lblPasswordLabel";
            this.lblPasswordLabel.Size = new Size(52, 15);
            this.lblPasswordLabel.TabIndex = 3;
            this.lblPasswordLabel.Text = "Пароль:";
            
            // txtPassword
            this.txtPassword.Location = new Point(30, 145);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new Size(340, 23);
            this.txtPassword.TabIndex = 4;
            
            // lblCaptchaLabel
            this.lblCaptchaLabel.AutoSize = true;
            this.lblCaptchaLabel.Location = new Point(30, 180);
            this.lblCaptchaLabel.Name = "lblCaptchaLabel";
            this.lblCaptchaLabel.Size = new Size(130, 15);
            this.lblCaptchaLabel.TabIndex = 5;
            this.lblCaptchaLabel.Text = "Введите код с картинки:";
            
            // lblCaptcha
            this.lblCaptcha.BackColor = Color.LightGray;
            this.lblCaptcha.Font = new Font("Courier New", 24F, FontStyle.Bold);
            this.lblCaptcha.Location = new Point(30, 200);
            this.lblCaptcha.Name = "lblCaptcha";
            this.lblCaptcha.Size = new Size(180, 40);
            this.lblCaptcha.TabIndex = 6;
            this.lblCaptcha.Text = "XXXXX";
            this.lblCaptcha.TextAlign = ContentAlignment.MiddleCenter;
            
            // txtCaptcha
            this.txtCaptcha.Location = new Point(220, 207);
            this.txtCaptcha.Name = "txtCaptcha";
            this.txtCaptcha.Size = new Size(150, 23);
            this.txtCaptcha.TabIndex = 7;
            
            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(0, 120, 215);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(30, 260);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(160, 36);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            
            // btnRegister
            this.btnRegister.Location = new Point(210, 260);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(160, 36);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "Регистрация";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            
            // LoginForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 320);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtCaptcha);
            this.Controls.Add(this.lblCaptcha);
            this.Controls.Add(this.lblCaptchaLabel);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPasswordLabel);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLoginLabel);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Вход - ИС Интернет-провайдер";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

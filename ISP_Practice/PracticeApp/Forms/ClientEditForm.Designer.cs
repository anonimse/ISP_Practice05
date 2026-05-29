namespace PracticeApp.Forms
{
    partial class ClientEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblContractNumber;
        private TextBox txtContractNumber;
        private Label lblContractDate;
        private DateTimePicker dtpContractDate;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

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
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblContractNumber = new Label();
            this.txtContractNumber = new TextBox();
            this.lblContractDate = new Label();
            this.dtpContractDate = new DateTimePicker();
            this.chkIsActive = new CheckBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();
            
            // lblFullName
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new Point(20, 20);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new Size(37, 15);
            this.lblFullName.Text = "ФИО:";
            
            // txtFullName
            this.txtFullName.Location = new Point(20, 40);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new Size(460, 23);
            this.txtFullName.TabIndex = 0;
            
            // lblAddress
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new Point(20, 75);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new Size(43, 15);
            this.lblAddress.Text = "Адрес:";
            
            // txtAddress
            this.txtAddress.Location = new Point(20, 95);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new Size(460, 23);
            this.txtAddress.TabIndex = 1;
            
            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new Point(20, 130);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new Size(58, 15);
            this.lblPhone.Text = "Телефон:";
            
            // txtPhone
            this.txtPhone.Location = new Point(20, 150);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new Size(220, 23);
            this.txtPhone.TabIndex = 2;
            
            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(260, 130);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(39, 15);
            this.lblEmail.Text = "Email:";
            
            // txtEmail
            this.txtEmail.Location = new Point(260, 150);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(220, 23);
            this.txtEmail.TabIndex = 3;
            
            // lblContractNumber
            this.lblContractNumber.AutoSize = true;
            this.lblContractNumber.Location = new Point(20, 185);
            this.lblContractNumber.Name = "lblContractNumber";
            this.lblContractNumber.Size = new Size(88, 15);
            this.lblContractNumber.Text = "Номер договора:";
            
            // txtContractNumber
            this.txtContractNumber.Location = new Point(20, 205);
            this.txtContractNumber.Name = "txtContractNumber";
            this.txtContractNumber.Size = new Size(220, 23);
            this.txtContractNumber.TabIndex = 4;
            
            // lblContractDate
            this.lblContractDate.AutoSize = true;
            this.lblContractDate.Location = new Point(260, 185);
            this.lblContractDate.Name = "lblContractDate";
            this.lblContractDate.Size = new Size(82, 15);
            this.lblContractDate.Text = "Дата договора:";
            
            // dtpContractDate
            this.dtpContractDate.Format = DateTimePickerFormat.Short;
            this.dtpContractDate.Location = new Point(260, 205);
            this.dtpContractDate.Name = "dtpContractDate";
            this.dtpContractDate.Size = new Size(220, 23);
            this.dtpContractDate.TabIndex = 5;
            
            // chkIsActive
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Location = new Point(20, 245);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new Size(71, 19);
            this.chkIsActive.TabIndex = 6;
            this.chkIsActive.Text = "Активен";
            this.chkIsActive.UseVisualStyleBackColor = true;
            
            // btnSave
            this.btnSave.BackColor = Color.FromArgb(0, 120, 215);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(20, 285);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(220, 35);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            
            // btnCancel
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new Point(260, 285);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(220, 35);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            
            // ClientEditForm
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new Size(500, 340);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.dtpContractDate);
            this.Controls.Add(this.lblContractDate);
            this.Controls.Add(this.txtContractNumber);
            this.Controls.Add(this.lblContractNumber);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ClientEditForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Клиент";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

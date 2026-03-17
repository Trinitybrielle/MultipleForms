namespace MultipleForms
{
    partial class NewCustomerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            txtEmail = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            grpNewCustomer = new GroupBox();
            grpNewCustomer.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(22, 71);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(185, 65);
            txtName.Name = "txtName";
            txtName.Size = new Size(583, 31);
            txtName.TabIndex = 1;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(22, 119);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(12, 189);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(132, 25);
            lblPhoneNumber.TabIndex = 3;
            lblPhoneNumber.Text = "Phone Number";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(185, 113);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(583, 31);
            txtPhoneNumber.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(185, 183);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(583, 31);
            txtEmail.TabIndex = 5;
            txtEmail.TextChanged += textBox3_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(538, 264);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(656, 264);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // grpNewCustomer
            // 
            grpNewCustomer.Controls.Add(btnClear);
            grpNewCustomer.Controls.Add(btnSave);
            grpNewCustomer.Controls.Add(txtName);
            grpNewCustomer.Controls.Add(txtPhoneNumber);
            grpNewCustomer.Controls.Add(lblName);
            grpNewCustomer.Controls.Add(txtEmail);
            grpNewCustomer.Controls.Add(lblEmail);
            grpNewCustomer.Controls.Add(lblPhoneNumber);
            grpNewCustomer.Location = new Point(0, 12);
            grpNewCustomer.Name = "grpNewCustomer";
            grpNewCustomer.Size = new Size(788, 426);
            grpNewCustomer.TabIndex = 9;
            grpNewCustomer.TabStop = false;
            grpNewCustomer.Text = "New Customer";
            grpNewCustomer.Enter += grpNewCustomer_Enter;
            // 
            // NewCustomerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 351);
            Controls.Add(grpNewCustomer);
            Name = "NewCustomerForm";
            Text = "NewCustomerForm";
            grpNewCustomer.ResumeLayout(false);
            grpNewCustomer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblEmail;
        private Label lblPhoneNumber;
        private TextBox txtPhoneNumber;
        private TextBox txtEmail;
        private Button btnSave;
        private Button btnClear;
        private GroupBox grpNewCustomer;
    }
}
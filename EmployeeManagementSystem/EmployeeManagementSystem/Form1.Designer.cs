namespace EmployeeManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txt_UserName = new TextBox();
            txt_password = new TextBox();
            btn_login = new Button();
            btn_clear = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(272, 56);
            label1.Name = "label1";
            label1.Size = new Size(202, 35);
            label1.TabIndex = 0;
            label1.Text = "ADMIN LOGIN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(158, 159);
            label2.Name = "label2";
            label2.Size = new Size(94, 18);
            label2.TabIndex = 1;
            label2.Text = "User Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 9F);
            label3.Location = new Point(162, 228);
            label3.Name = "label3";
            label3.Size = new Size(90, 18);
            label3.TabIndex = 2;
            label3.Text = "Password:";
            // 
            // txt_UserName
            // 
            txt_UserName.Location = new Point(256, 156);
            txt_UserName.Name = "txt_UserName";
            txt_UserName.Size = new Size(258, 27);
            txt_UserName.TabIndex = 3;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(256, 223);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(258, 27);
            txt_password.TabIndex = 4;
            // 
            // btn_login
            // 
            btn_login.BackColor = SystemColors.ControlLightLight;
            btn_login.Location = new Point(272, 292);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(94, 53);
            btn_login.TabIndex = 5;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = false;
            btn_login.Click += btn_login_Click;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = SystemColors.ControlLightLight;
            btn_clear.Location = new Point(402, 292);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(94, 53);
            btn_clear.TabIndex = 6;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = false;
            btn_clear.Click += btn_clear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_clear);
            Controls.Add(btn_login);
            Controls.Add(txt_password);
            Controls.Add(txt_UserName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Admin Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txt_UserName;
        private TextBox txt_password;
        private Button btn_login;
        private Button btn_clear;
    }
}

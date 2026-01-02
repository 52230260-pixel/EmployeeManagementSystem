namespace EmployeeManagementSystem
{
    partial class Form2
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
            txt_fname = new TextBox();
            txt_lname = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dgv_employees = new DataGridView();
            label4 = new Label();
            groupBox1 = new GroupBox();
            label7 = new Label();
            txt_notes = new TextBox();
            rb_absent = new RadioButton();
            rb_present = new RadioButton();
            btn_save = new Button();
            btn_add = new Button();
            btn_clear = new Button();
            textBox1 = new TextBox();
            label5 = new Label();
            btn_update = new Button();
            btn_delete = new Button();
            label6 = new Label();
            dtp_attendance = new DateTimePicker();
            cb_jobtitle = new ComboBox();
            btn_viewanalysis = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_employees).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_fname
            // 
            txt_fname.Location = new Point(105, 88);
            txt_fname.Name = "txt_fname";
            txt_fname.Size = new Size(271, 27);
            txt_fname.TabIndex = 0;
            // 
            // txt_lname
            // 
            txt_lname.Location = new Point(105, 159);
            txt_lname.Name = "txt_lname";
            txt_lname.Size = new Size(271, 27);
            txt_lname.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 91);
            label1.Name = "label1";
            label1.Size = new Size(90, 20);
            label1.TabIndex = 3;
            label1.Text = "First Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(6, 159);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 4;
            label2.Text = "Last Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(21, 229);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 5;
            label3.Text = "Job Title:";
            // 
            // dgv_employees
            // 
            dgv_employees.AllowUserToAddRows = false;
            dgv_employees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_employees.BackgroundColor = SystemColors.HighlightText;
            dgv_employees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_employees.GridColor = SystemColors.ScrollBar;
            dgv_employees.Location = new Point(12, 372);
            dgv_employees.MultiSelect = false;
            dgv_employees.Name = "dgv_employees";
            dgv_employees.ReadOnly = true;
            dgv_employees.RowHeadersWidth = 51;
            dgv_employees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_employees.Size = new Size(900, 228);
            dgv_employees.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(235, 22);
            label4.Name = "label4";
            label4.Size = new Size(358, 33);
            label4.TabIndex = 7;
            label4.Text = "Employees Management";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txt_notes);
            groupBox1.Controls.Add(rb_absent);
            groupBox1.Controls.Add(rb_present);
            groupBox1.Controls.Add(btn_save);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 628);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 91);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Attendance:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(308, 16);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 4;
            label7.Text = "Notes:";
            // 
            // txt_notes
            // 
            txt_notes.Location = new Point(307, 40);
            txt_notes.Name = "txt_notes";
            txt_notes.Size = new Size(233, 27);
            txt_notes.TabIndex = 3;
            // 
            // rb_absent
            // 
            rb_absent.AutoSize = true;
            rb_absent.Location = new Point(194, 42);
            rb_absent.Name = "rb_absent";
            rb_absent.Size = new Size(80, 24);
            rb_absent.TabIndex = 2;
            rb_absent.TabStop = true;
            rb_absent.Text = "Absent";
            rb_absent.UseVisualStyleBackColor = true;
            // 
            // rb_present
            // 
            rb_present.AutoSize = true;
            rb_present.Location = new Point(37, 40);
            rb_present.Name = "rb_present";
            rb_present.Size = new Size(83, 24);
            rb_present.TabIndex = 1;
            rb_present.TabStop = true;
            rb_present.Text = "Present";
            rb_present.UseVisualStyleBackColor = true;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.LightSkyBlue;
            btn_save.Location = new Point(648, 37);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(94, 29);
            btn_save.TabIndex = 0;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click_1;
            // 
            // btn_add
            // 
            btn_add.BackColor = Color.LightSkyBlue;
            btn_add.Location = new Point(125, 279);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(94, 29);
            btn_add.TabIndex = 9;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += btn_add_Click;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = Color.FromArgb(255, 128, 128);
            btn_clear.Location = new Point(257, 279);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(94, 29);
            btn_clear.TabIndex = 10;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = false;
            btn_clear.Click += btn_clear_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(105, 339);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(201, 27);
            textBox1.TabIndex = 11;
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(37, 342);
            label5.Name = "label5";
            label5.Size = new Size(59, 20);
            label5.TabIndex = 12;
            label5.Text = "Search:";
            // 
            // btn_update
            // 
            btn_update.BackColor = Color.LightSkyBlue;
            btn_update.Location = new Point(445, 278);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(94, 54);
            btn_update.TabIndex = 13;
            btn_update.Text = "Update";
            btn_update.UseVisualStyleBackColor = false;
            btn_update.Click += btn_update_Click;
            // 
            // btn_delete
            // 
            btn_delete.BackColor = Color.FromArgb(255, 128, 128);
            btn_delete.Location = new Point(555, 278);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 54);
            btn_delete.TabIndex = 14;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = false;
            btn_delete.Click += btn_delete_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(505, 229);
            label6.Name = "label6";
            label6.Size = new Size(88, 28);
            label6.TabIndex = 15;
            label6.Text = "Actions:";
            // 
            // dtp_attendance
            // 
            dtp_attendance.Location = new Point(643, 337);
            dtp_attendance.Name = "dtp_attendance";
            dtp_attendance.Size = new Size(250, 27);
            dtp_attendance.TabIndex = 16;
            // 
            // cb_jobtitle
            // 
            cb_jobtitle.FormattingEnabled = true;
            cb_jobtitle.Items.AddRange(new object[] { "Manager", "Cleaner", "Employee", "Coffee man" });
            cb_jobtitle.Location = new Point(105, 229);
            cb_jobtitle.Name = "cb_jobtitle";
            cb_jobtitle.Size = new Size(271, 28);
            cb_jobtitle.TabIndex = 17;
            // 
            // btn_viewanalysis
            // 
            btn_viewanalysis.BackColor = Color.SkyBlue;
            btn_viewanalysis.Location = new Point(292, 728);
            btn_viewanalysis.Name = "btn_viewanalysis";
            btn_viewanalysis.Size = new Size(176, 48);
            btn_viewanalysis.TabIndex = 18;
            btn_viewanalysis.Text = "View Analysis";
            btn_viewanalysis.UseVisualStyleBackColor = false;
            btn_viewanalysis.Click += btn_viewanalysis_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(984, 812);
            Controls.Add(btn_viewanalysis);
            Controls.Add(cb_jobtitle);
            Controls.Add(dtp_attendance);
            Controls.Add(label6);
            Controls.Add(btn_delete);
            Controls.Add(btn_update);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(btn_clear);
            Controls.Add(btn_add);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Controls.Add(dgv_employees);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_lname);
            Controls.Add(txt_fname);
            Name = "Form2";
            Text = "Employee Management";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_employees).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_fname;
        private TextBox txt_lname;
        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView dgv_employees;
        private Label label4;
        private GroupBox groupBox1;
        private RadioButton rb_absent;
        private RadioButton rb_present;
        private Button btn_save;
        private Button btn_add;
        private Button btn_clear;
        private TextBox textBox1;
        private Label label5;
        private Button btn_update;
        private Button btn_delete;
        private Label label6;
        private DateTimePicker dtp_attendance;
        private ComboBox cb_jobtitle;
        private TextBox txt_notes;
        private Label label7;
        private Button btn_viewanalysis;
    }
}
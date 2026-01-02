namespace EmployeeManagementSystem
{
    partial class Form3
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
            lb_present = new ListBox();
            lb_absent = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btn_showpresent = new Button();
            btn_showabsent = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // lb_present
            // 
            lb_present.FormattingEnabled = true;
            lb_present.Location = new Point(37, 145);
            lb_present.Name = "lb_present";
            lb_present.Size = new Size(310, 324);
            lb_present.TabIndex = 0;
            // 
            // lb_absent
            // 
            lb_absent.FormattingEnabled = true;
            lb_absent.Location = new Point(462, 145);
            lb_absent.Name = "lb_absent";
            lb_absent.Size = new Size(314, 324);
            lb_absent.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(340, 50);
            label1.Name = "label1";
            label1.Size = new Size(153, 35);
            label1.TabIndex = 2;
            label1.Text = "Analysis";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(88, 113);
            label2.Name = "label2";
            label2.Size = new Size(194, 21);
            label2.TabIndex = 3;
            label2.Text = "Present Employees";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 10.8F);
            label3.Location = new Point(529, 113);
            label3.Name = "label3";
            label3.Size = new Size(182, 21);
            label3.TabIndex = 4;
            label3.Text = "Absent Employees";
            // 
            // btn_showpresent
            // 
            btn_showpresent.BackColor = Color.LightSkyBlue;
            btn_showpresent.Location = new Point(107, 499);
            btn_showpresent.Name = "btn_showpresent";
            btn_showpresent.Size = new Size(154, 43);
            btn_showpresent.TabIndex = 5;
            btn_showpresent.Text = "Show Presents";
            btn_showpresent.UseVisualStyleBackColor = false;
            btn_showpresent.Click += btn_showpresent_Click;
            // 
            // btn_showabsent
            // 
            btn_showabsent.BackColor = Color.LightSkyBlue;
            btn_showabsent.Location = new Point(529, 499);
            btn_showabsent.Name = "btn_showabsent";
            btn_showabsent.Size = new Size(182, 43);
            btn_showabsent.TabIndex = 6;
            btn_showabsent.Text = "Show Absents";
            btn_showabsent.UseVisualStyleBackColor = false;
            btn_showabsent.Click += btn_showabsent_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.LightBlue;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(12, 26);
            button3.Name = "button3";
            button3.Size = new Size(56, 29);
            button3.TabIndex = 7;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGoldenrodYellow;
            ClientSize = new Size(866, 596);
            Controls.Add(button3);
            Controls.Add(btn_showabsent);
            Controls.Add(btn_showpresent);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lb_absent);
            Controls.Add(lb_present);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lb_present;
        private ListBox lb_absent;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btn_showpresent;
        private Button btn_showabsent;
        private Button button3;
    }
}
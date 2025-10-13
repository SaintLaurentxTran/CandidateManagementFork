namespace BaiTap
{
    partial class frmTimUngVien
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
            label1 = new Label();
            cboJob = new ComboBox();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtExp = new TextBox();
            txtSalary = new TextBox();
            txtSkill = new TextBox();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            btnExport = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 163);
            label1.Name = "label1";
            label1.Size = new Size(122, 17);
            label1.TabIndex = 0;
            label1.Text = "Ứng viên phù hợp:";
            label1.Click += label1_Click;
            // 
            // cboJob
            // 
            cboJob.FormattingEnabled = true;
            cboJob.Location = new Point(172, 8);
            cboJob.Name = "cboJob";
            cboJob.Size = new Size(395, 23);
            cboJob.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtSkill);
            groupBox1.Controls.Add(txtSalary);
            groupBox1.Controls.Add(txtExp);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(172, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(608, 122);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin mô tả";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 31);
            label2.Name = "label2";
            label2.Size = new Size(182, 17);
            label2.TabIndex = 0;
            label2.Text = "Yêu cầu kinh nghiệm ít nhất:";
            label2.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 60);
            label3.Name = "label3";
            label3.Size = new Size(76, 17);
            label3.TabIndex = 0;
            label3.Text = "Mức lương:";
            label3.Click += label1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(21, 89);
            label4.Name = "label4";
            label4.Size = new Size(34, 17);
            label4.TabIndex = 0;
            label4.Text = "Skill:";
            label4.Click += label1_Click;
            // 
            // txtExp
            // 
            txtExp.Location = new Point(209, 30);
            txtExp.Name = "txtExp";
            txtExp.Size = new Size(180, 23);
            txtExp.TabIndex = 1;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(209, 59);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(180, 23);
            txtSalary.TabIndex = 1;
            // 
            // txtSkill
            // 
            txtSkill.Location = new Point(209, 88);
            txtSkill.Name = "txtSkill";
            txtSkill.Size = new Size(180, 23);
            txtSkill.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(60, 9);
            label5.Name = "label5";
            label5.Size = new Size(106, 17);
            label5.TabIndex = 0;
            label5.Text = "Vị trí ứng tuyển:";
            label5.Click += label1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            dataGridView1.Location = new Point(172, 165);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(608, 248);
            dataGridView1.TabIndex = 3;
            // 
            // Column1
            // 
            Column1.HeaderText = "CVNo";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "FullName";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "EmailAddress";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "WorkExperience";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "ExpectedSalary";
            Column5.Name = "Column5";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(705, 419);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 23);
            btnExport.TabIndex = 4;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // frmTimUngVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExport);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Controls.Add(cboJob);
            Controls.Add(label5);
            Controls.Add(label1);
            Name = "frmTimUngVien";
            Text = "frmTimUngVien";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboJob;
        private GroupBox groupBox1;
        private TextBox txtSkill;
        private TextBox txtSalary;
        private TextBox txtExp;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Button btnExport;
    }
}
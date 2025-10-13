namespace BaiTap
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
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            clbSkills = new CheckedListBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtSalary = new TextBox();
            txtExperience = new TextBox();
            txtEmail = new TextBox();
            txtFullName = new TextBox();
            dgvCandidates = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            contextMenuStrip1 = new ContextMenuStrip(components);
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            chứcNăngToolStripMenuItem1 = new ToolStripMenuItem();
            tìmỨngViênPhùHợpToolStripMenuItem = new ToolStripMenuItem();
            btnDelete = new Button();
            btnUpdate = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidates).BeginInit();
            contextMenuStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(clbSkills);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtSalary);
            groupBox1.Controls.Add(txtExperience);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtFullName);
            groupBox1.Location = new Point(12, 49);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(403, 500);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin ứng viên";
            // 
            // clbSkills
            // 
            clbSkills.FormattingEnabled = true;
            clbSkills.Location = new Point(143, 215);
            clbSkills.Name = "clbSkills";
            clbSkills.Size = new Size(254, 94);
            clbSkills.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(6, 174);
            label4.Name = "label4";
            label4.Size = new Size(187, 21);
            label4.TabIndex = 1;
            label4.Text = "Mức lương mong muốn:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(6, 138);
            label3.Name = "label3";
            label3.Size = new Size(161, 21);
            label3.TabIndex = 1;
            label3.Text = "Số năm kinh nghiệm:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 100);
            label5.Name = "label5";
            label5.Size = new Size(52, 21);
            label5.TabIndex = 1;
            label5.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 215);
            label2.Name = "label2";
            label2.Size = new Size(72, 21);
            label2.TabIndex = 1;
            label2.Text = "Kỹ năng:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 65);
            label1.Name = "label1";
            label1.Size = new Size(131, 21);
            label1.TabIndex = 1;
            label1.Text = "Họ tên ứng viên:";
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(204, 174);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(193, 23);
            txtSalary.TabIndex = 0;
            // 
            // txtExperience
            // 
            txtExperience.Location = new Point(204, 136);
            txtExperience.Name = "txtExperience";
            txtExperience.Size = new Size(193, 23);
            txtExperience.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(143, 98);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(254, 23);
            txtEmail.TabIndex = 0;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(143, 65);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(254, 23);
            txtFullName.TabIndex = 0;
            // 
            // dgvCandidates
            // 
            dgvCandidates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCandidates.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dgvCandidates.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvCandidates.Location = new Point(421, 49);
            dgvCandidates.Name = "dgvCandidates";
            dgvCandidates.Size = new Size(566, 500);
            dgvCandidates.TabIndex = 1;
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
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(133, 26);
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(132, 22);
            chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(999, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem1
            // 
            chứcNăngToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { tìmỨngViênPhùHợpToolStripMenuItem });
            chứcNăngToolStripMenuItem1.Name = "chứcNăngToolStripMenuItem1";
            chứcNăngToolStripMenuItem1.Size = new Size(77, 20);
            chứcNăngToolStripMenuItem1.Text = "Chức năng";
            // 
            // tìmỨngViênPhùHợpToolStripMenuItem
            // 
            tìmỨngViênPhùHợpToolStripMenuItem.Name = "tìmỨngViênPhùHợpToolStripMenuItem";
            tìmỨngViênPhùHợpToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            tìmỨngViênPhùHợpToolStripMenuItem.Size = new Size(231, 22);
            tìmỨngViênPhùHợpToolStripMenuItem.Text = "Tìm ứng viên phù hợp";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(285, 429);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(97, 46);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(182, 429);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(97, 46);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(999, 591);
            Controls.Add(menuStrip1);
            Controls.Add(dgvCandidates);
            Controls.Add(groupBox1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Ứng tuyển";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCandidates).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox comboBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtSalary;
        private TextBox txtExperience;
        private TextBox txtEmail;
        private TextBox txtFullName;
        private Button button2;
        private Button button1;
        private Label label5;
        private DataGridView dgvCandidates;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem1;
        private ToolStripMenuItem tìmỨngViênPhùHợpToolStripMenuItem;
        private CheckedListBox clbSkills;
        private Button btnUpdate;
        private Button btnDelete;
    }
}

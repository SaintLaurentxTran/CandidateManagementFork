using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ASM_7._1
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
            this.label1 = new System.Windows.Forms.Label();
            this.cboViTriUngTuyen = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtKyNang = new System.Windows.Forms.TextBox();
            this.txtLuong = new System.Windows.Forms.TextBox();
            this.txtYeuCauKinhNghiemItNhat = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvUngVienPhuHop = new System.Windows.Forms.DataGridView();
            this.btnXuatThongTin = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVienPhuHop)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 220);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ứng viên phù hợp:";
            // 
            // cboViTriUngTuyen
            // 
            this.cboViTriUngTuyen.FormattingEnabled = true;
            this.cboViTriUngTuyen.Location = new System.Drawing.Point(220, 11);
            this.cboViTriUngTuyen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboViTriUngTuyen.Name = "cboViTriUngTuyen";
            this.cboViTriUngTuyen.Size = new System.Drawing.Size(506, 28);
            this.cboViTriUngTuyen.TabIndex = 1;
            this.cboViTriUngTuyen.SelectedIndexChanged += new System.EventHandler(this.cboViTriUngTuyen_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtKyNang);
            this.groupBox1.Controls.Add(this.txtLuong);
            this.groupBox1.Controls.Add(this.txtYeuCauKinhNghiemItNhat);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(220, 49);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(782, 163);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin mô tả";
            // 
            // txtKyNang
            // 
            this.txtKyNang.Location = new System.Drawing.Point(309, 120);
            this.txtKyNang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtKyNang.Name = "txtKyNang";
            this.txtKyNang.Size = new System.Drawing.Size(230, 26);
            this.txtKyNang.TabIndex = 1;
            // 
            // txtLuong
            // 
            this.txtLuong.Location = new System.Drawing.Point(309, 80);
            this.txtLuong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtLuong.Name = "txtLuong";
            this.txtLuong.Size = new System.Drawing.Size(230, 26);
            this.txtLuong.TabIndex = 1;
            // 
            // txtYeuCauKinhNghiemItNhat
            // 
            this.txtYeuCauKinhNghiemItNhat.Location = new System.Drawing.Point(309, 42);
            this.txtYeuCauKinhNghiemItNhat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtYeuCauKinhNghiemItNhat.Name = "txtYeuCauKinhNghiemItNhat";
            this.txtYeuCauKinhNghiemItNhat.Size = new System.Drawing.Size(230, 26);
            this.txtYeuCauKinhNghiemItNhat.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 118);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 28);
            this.label4.TabIndex = 0;
            this.label4.Text = "Skill:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 80);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 28);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mức lương:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(274, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "Yêu cầu kinh nghiệm ít nhất:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(52, 11);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(160, 28);
            this.label5.TabIndex = 0;
            this.label5.Text = "Vị trí ứng tuyển:";
            // 
            // dgvUngVienPhuHop
            // 
            this.dgvUngVienPhuHop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUngVienPhuHop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUngVienPhuHop.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvUngVienPhuHop.Location = new System.Drawing.Point(220, 220);
            this.dgvUngVienPhuHop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvUngVienPhuHop.Name = "dgvUngVienPhuHop";
            this.dgvUngVienPhuHop.RowHeadersWidth = 62;
            this.dgvUngVienPhuHop.Size = new System.Drawing.Size(782, 331);
            this.dgvUngVienPhuHop.TabIndex = 3;
            // 
            // btnXuatThongTin
            // 
            this.btnXuatThongTin.Location = new System.Drawing.Point(906, 558);
            this.btnXuatThongTin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXuatThongTin.Name = "btnXuatThongTin";
            this.btnXuatThongTin.Size = new System.Drawing.Size(96, 31);
            this.btnXuatThongTin.TabIndex = 4;
            this.btnXuatThongTin.Text = "Export";
            this.btnXuatThongTin.UseVisualStyleBackColor = true;
            this.btnXuatThongTin.Click += new System.EventHandler(this.btnXuatThongTin_Click);
            // 
            // frmTimUngVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1029, 600);
            this.Controls.Add(this.btnXuatThongTin);
            this.Controls.Add(this.dgvUngVienPhuHop);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cboViTriUngTuyen);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmTimUngVien";
            this.Text = "frmTimUngVien";
            this.Load += new System.EventHandler(this.frmTimUngVien_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVienPhuHop)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private ComboBox cboViTriUngTuyen;
        private GroupBox groupBox1;
        private TextBox txtKyNang;
        private TextBox txtLuong;
        private TextBox txtYeuCauKinhNghiemItNhat;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private DataGridView dgvUngVienPhuHop;
        private Button btnXuatThongTin;
    }
}
using ASM_7._1.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace ASM_7._1
{
    public partial class frmTimUngVien : Form
    {

        private Model1 db = new Model1();

        public frmTimUngVien()
        {
            InitializeComponent();
        }

        private void frmTimUngVien_Load(object sender, EventArgs e)
        {
            cboViTriUngTuyen.Items.AddRange(new string[] { "Fresher", "Junior", "Mid-level", "Senior" });
        }

        private void cboViTriUngTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cboViTriUngTuyen.Text)
            {
                case "Fresher": txtYeuCauKinhNghiemItNhat.Text = "0"; break;
                case "Junior": txtYeuCauKinhNghiemItNhat.Text = "1"; break;
                case "Mid-level": txtYeuCauKinhNghiemItNhat.Text = "2"; break;
                case "Senior": txtYeuCauKinhNghiemItNhat.Text = "5"; break;
            }
        }

        private void btnXuatThongTin_Click(object sender, EventArgs e)
        {
            try
            {
                string viTri = cboViTriUngTuyen.Text.Trim();
                string kyNang = txtKyNang.Text.Trim();
                string txtKinhNghiem = txtYeuCauKinhNghiemItNhat.Text.Trim();
                string txtLuong = this.txtLuong.Text.Trim();

                var query = db.Candidates.Include("Skills").AsQueryable();

                if (!string.IsNullOrEmpty(viTri))
                {
                    switch (viTri)
                    {
                        case "Fresher":
                            query = query.Where(u => u.WorkExperienceYear < 1);
                            break;
                        case "Junior":
                            query = query.Where(u => u.WorkExperienceYear < 2);
                            break;
                        case "Mid-level":
                            query = query.Where(u => u.WorkExperienceYear >= 2 && u.WorkExperienceYear <= 5);
                            break;
                        case "Senior":
                            query = query.Where(u => u.WorkExperienceYear >= 5);
                            break;
                    }
                }

                if (int.TryParse(txtKinhNghiem, out int kinhNghiem))
                {
                    query = query.Where(u => u.WorkExperienceYear >= kinhNghiem);
                }

                if (decimal.TryParse(txtLuong, out decimal luongYeuCau))
                {
                    query = query.Where(u => u.ExpectedSalary <= luongYeuCau);
                }

                if (!string.IsNullOrEmpty(kyNang))
                {
                    query = query.Where(u => u.Skills.Any(s => s.SkillName.Contains(kyNang)));
                }

                var danhSachPhuHop = query
                    .Select(u => new
                    {
                        u.CVNo,
                        u.FullName,
                        u.EmailAddress,
                        u.WorkExperienceYear,
                        u.ExpectedSalary
                    })
                    .ToList();

                dgvUngVienPhuHop.DataSource = danhSachPhuHop;
                dgvUngVienPhuHop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvUngVienPhuHop.Columns[dgvUngVienPhuHop.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi tìm ứng viên:\n" + ex.Message,
                                "Thông báo lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }



    }
}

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
    public partial class Form1 : Form
    {

        private Model1 db = new Model1();
        private Candidate ungVienDangChon;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            try
            {
                db = new Model1();

                NapDuLieuUngVien();
                NapKyNang();
                ClearThongTinUngVien();

                this.BeginInvoke((MethodInvoker)delegate
                {
                    txtHoTen.Focus();
                });

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi động chương trình:\n" + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void NapDuLieuUngVien()
        {
            try
            {
                dgvUngVien.Columns.Clear();
                dgvUngVien.AutoGenerateColumns = false;

                dgvUngVien.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "CVNo",
                    HeaderText = "CVNo",
                    DataPropertyName = "CVNo",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                });

                dgvUngVien.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "FullName",
                    HeaderText = "FullName",
                    DataPropertyName = "FullName",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                });

                dgvUngVien.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "EmailAddress",
                    HeaderText = "EmailAddress",
                    DataPropertyName = "EmailAddress",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                });

                dgvUngVien.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "WorkExperienceYear",
                    HeaderText = "WorkExperienceYear",
                    DataPropertyName = "WorkExperienceYear",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                });

                dgvUngVien.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ExpectedSalary",
                    HeaderText = "ExpectedSalary",
                    DataPropertyName = "ExpectedSalary",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });

                // ⚠️ Load thực thể thật, không dùng Select new {...}
                var danhSachUngVien = db.Candidates.Include("Skills").ToList();

                dgvUngVien.DataSource = danhSachUngVien;

                dgvUngVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvUngVien.Columns[dgvUngVien.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp dữ liệu ứng viên:\n" + ex.Message,
                                "Thông báo lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void NapKyNang()
        {
            clbKyNang.Items.Clear();
            var kyNangList = db.Skills.ToList();
            foreach (var kn in kyNangList)
            {
                clbKyNang.Items.Add(kn.SkillName);
            }
        }

        private void dgvUngVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int cvNo = Convert.ToInt32(dgvUngVien.Rows[e.RowIndex].Cells["CVNo"].Value);
                ungVienDangChon = db.Candidates.Include("Skills").FirstOrDefault(c => c.CVNo == cvNo);

                if (ungVienDangChon != null)
                {
                    txtHoTen.Text = ungVienDangChon.FullName;
                    txtEmail.Text = ungVienDangChon.EmailAddress;
                    txtNamKinhNghiem.Text = ungVienDangChon.WorkExperienceYear.ToString();
                    txtLuongMongMuon.Text = ungVienDangChon.ExpectedSalary.ToString();

                    // Đánh dấu kỹ năng
                    for (int i = 0; i < clbKyNang.Items.Count; i++)
                    {
                        var skillName = clbKyNang.Items[i].ToString();
                        clbKyNang.SetItemChecked(i, ungVienDangChon.Skills.Any(s => s.SkillName == skillName));
                    }
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (ungVienDangChon == null) return;

            ungVienDangChon.FullName = txtHoTen.Text;
            ungVienDangChon.EmailAddress = txtEmail.Text;
            ungVienDangChon.WorkExperienceYear = int.Parse(txtNamKinhNghiem.Text);
            ungVienDangChon.ExpectedSalary = decimal.Parse(txtLuongMongMuon.Text);

            ungVienDangChon.Skills.Clear();
            foreach (var item in clbKyNang.CheckedItems)
            {
                var skill = db.Skills.FirstOrDefault(s => s.SkillName == item.ToString());
                if (skill != null)
                    ungVienDangChon.Skills.Add(skill);
            }

            db.SaveChanges();
            MessageBox.Show("Cập nhật thành công!");
            NapDuLieuUngVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (ungVienDangChon == null) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa ứng viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.Candidates.Remove(ungVienDangChon);
                db.SaveChanges();
                NapDuLieuUngVien();
                MessageBox.Show("Đã xóa!");
            }
        }

        private void tìmỨngViênPhùHợpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTimUngVien f = new frmTimUngVien();
            f.ShowDialog();
        }

        private void dgvUngVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUngVien.CurrentRow == null) return;
            ungVienDangChon = dgvUngVien.CurrentRow.DataBoundItem as Candidate;

            if (ungVienDangChon != null)
            {
                txtHoTen.Text = ungVienDangChon.FullName;
                txtEmail.Text = ungVienDangChon.EmailAddress;
                txtNamKinhNghiem.Text = ungVienDangChon.WorkExperienceYear.ToString();
                txtLuongMongMuon.Text = ungVienDangChon.ExpectedSalary.ToString();

                // Load kỹ năng
                foreach (int i in Enumerable.Range(0, clbKyNang.Items.Count))
                {
                    string skillName = clbKyNang.Items[i].ToString();
                    clbKyNang.SetItemChecked(i, ungVienDangChon.Skills.Any(s => s.SkillName == skillName));
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var ungVienMoi = new Candidate
                {
                    FullName = txtHoTen.Text,
                    EmailAddress = txtEmail.Text,
                    WorkExperienceYear = int.TryParse(txtNamKinhNghiem.Text, out int namKN) ? namKN : 0,
                    ExpectedSalary = decimal.TryParse(txtLuongMongMuon.Text, out decimal luong) ? luong : 0,
                    Skills = new HashSet<Skill>()
                };

                foreach (var item in clbKyNang.CheckedItems)
                {
                    var skill = db.Skills.FirstOrDefault(s => s.SkillName == item.ToString());
                    if (skill != null)
                        ungVienMoi.Skills.Add(skill);
                }

                db.Candidates.Add(ungVienMoi);
                db.SaveChanges();

                MessageBox.Show("Thêm ứng viên mới thành công!");
                NapDuLieuUngVien();
                ClearThongTinUngVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm ứng viên mới: " + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }


        private void ClearThongTinUngVien()
        {
            txtHoTen.Clear();
            txtEmail.Clear();
            txtNamKinhNghiem.Clear();
            txtLuongMongMuon.Clear();

            for (int i = 0; i < clbKyNang.Items.Count; i++)
            {
                clbKyNang.SetItemChecked(i, false);
            }

            ungVienDangChon = null;

            txtHoTen.Focus();
        }


    }
}

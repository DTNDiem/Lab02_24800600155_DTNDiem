
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Bai02_QuanLySV
{
    public partial class Form1 : Form
    {
        List<SinhVien> danhSach = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();

            cboKhoa.Items.Add("Công nghệ thông tin");
            cboKhoa.Items.Add("Quản trị kinh doanh");
            cboKhoa.Items.Add("Ngôn ngữ Anh");
            cboKhoa.Items.Add("Marketing");

            cboKhoa.SelectedIndex = 0;

            radioButton1.Checked = true;

            TaoCot();

            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            HienThiDanhSach();
        }

        private void TaoCot()
        {
            dgvSinhVien.Columns.Clear();

            dgvSinhVien.Columns.Add("MaSV", "Mã SV");
            dgvSinhVien.Columns.Add("HoTen", "Họ và tên");
            dgvSinhVien.Columns.Add("NgaySinh", "Ngày sinh");
            dgvSinhVien.Columns.Add("GioiTinh", "Giới tính");
            dgvSinhVien.Columns.Add("DiemTB", "Điểm TB");
            dgvSinhVien.Columns.Add("Khoa", "Khoa");
        }

        private void HienThiDanhSach()
        {
            dgvSinhVien.Rows.Clear();

            foreach (SinhVien sv in danhSach)
            {
                if (sv.MaSV.ToLower().Contains(txtTimKiem.Text.ToLower()) ||
                    sv.HoTen.ToLower().Contains(txtTimKiem.Text.ToLower()))
                {
                    dgvSinhVien.Rows.Add(
                        sv.MaSV,
                        sv.HoTen,
                        sv.NgaySinh.ToString("dd/MM/yyyy"),
                        sv.GioiTinh,
                        sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "",
                        sv.Khoa
                    );
                }
            }

            lblTongSoSV.Text = "Tổng số sinh viên: " + danhSach.Count;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên và họ tên!");
                return;
            }

            foreach (SinhVien sv in danhSach)
            {
                if (sv.MaSV == txtMaSV.Text.Trim())
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }
            }

            double? diem = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                double kq;

                if (!double.TryParse(txtDiemTB.Text, NumberStyles.Any,
                    CultureInfo.CurrentCulture, out kq))
                {
                    MessageBox.Show("Điểm trung bình không hợp lệ!");
                    return;
                }

                if (kq < 0 || kq > 10)
                {
                    MessageBox.Show("Điểm phải từ 0 đến 10!");
                    return;
                }

                diem = kq;
            }

            string gioiTinh = radioButton1.Checked ? "Nam" : "Nữ";

            SinhVien svMoi = new SinhVien(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                dtpNgaySinh.Value,
                gioiTinh,
                diem,
                cboKhoa.Text
            );

            danhSach.Add(svMoi);

            HienThiDanhSach();
            LamMoi();

            MessageBox.Show("Thêm sinh viên thành công!");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật!");
                return;
            }

            string maCu = dgvSinhVien.CurrentRow.Cells[0].Value.ToString();

            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            foreach (SinhVien sv in danhSach)
            {
                if (sv.MaSV == txtMaSV.Text.Trim() && sv.MaSV != maCu)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }
            }

            double? diem = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                double kq;

                if (!double.TryParse(txtDiemTB.Text, NumberStyles.Any,
                    CultureInfo.CurrentCulture, out kq) || kq < 0 || kq > 10)
                {
                    MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                    return;
                }

                diem = kq;
            }

            foreach (SinhVien sv in danhSach)
            {
                if (sv.MaSV == maCu)
                {
                    sv.MaSV = txtMaSV.Text.Trim();
                    sv.HoTen = txtHoTen.Text.Trim();
                    sv.NgaySinh = dtpNgaySinh.Value;
                    sv.GioiTinh = radioButton1.Checked ? "Nam" : "Nữ";
                    sv.DiemTB = diem;
                    sv.Khoa = cboKhoa.Text;
                    break;
                }
            }

            HienThiDanhSach();
            LamMoi();

            MessageBox.Show("Cập nhật thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            string maSV = dgvSinhVien.CurrentRow.Cells[0].Value.ToString();

            DialogResult chon = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (chon == DialogResult.Yes)
            {
                for (int i = 0; i < danhSach.Count; i++)
                {
                    if (danhSach[i].MaSV == maSV)
                    {
                        danhSach.RemoveAt(i);
                        break;
                    }
                }

                HienThiDanhSach();
                LamMoi();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            dtpNgaySinh.Value = DateTime.Now;
            radioButton1.Checked = true;

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaSV.Text = dgvSinhVien.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtHoTen.Text = dgvSinhVien.Rows[e.RowIndex].Cells[1].Value.ToString();

                dtpNgaySinh.Value = DateTime.ParseExact(
                    dgvSinhVien.Rows[e.RowIndex].Cells[2].Value.ToString(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture
                );

                string gioiTinh = dgvSinhVien.Rows[e.RowIndex].Cells[3].Value.ToString();

                radioButton1.Checked = gioiTinh == "Nam";
                radioButton2.Checked = gioiTinh == "Nữ";

                txtDiemTB.Text = dgvSinhVien.Rows[e.RowIndex].Cells[4].Value.ToString();

                cboKhoa.Text = dgvSinhVien.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
        }
    }
}

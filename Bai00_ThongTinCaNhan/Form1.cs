using System.Collections.Generic;
namespace Bai00_ThongTinCaNhan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập họ tên!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtHoTen.Focus();
                return;
            }

            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";

            int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;

            List<string> soThich = new List<string>();

            if (chkDocSach.Checked)
                soThich.Add("Đọc sách");

            if (chkTheThao.Checked)
                soThich.Add("Thể thao");

            if (chkAmNhac.Checked)
                soThich.Add("Âm nhạc");

            string chuoiSoThich = soThich.Count > 0
                ? string.Join(", ", soThich)
                : "Chưa chọn sở thích nào";

            lblKetQua.Text = $"Xin chào {gioiTinh} {txtHoTen.Text}, {tuoi} tuổi.\n" +
                             $"Sở thích: {chuoiSoThich}";


        }
    }
}

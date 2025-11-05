using BUL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Chains
{
    public partial class Frm_KhachHang : Form
    {
        //khai báo biến
        private BUL_KhachHang bulKhachHang = new BUL_KhachHang();
        private string chucNang = "";
        int MaKh = -1;
        public Frm_KhachHang()
        {
            InitializeComponent();
            LoadDSKhachHang();
            dgvKhachHang.Columns["MaKH"].Visible = false;
            dgvKhachHang.Columns["TRANGTHAI"].Visible = false;
            txtEmailKH.Enabled = false;
        }


        // ===============================
        // ==== CÁC HÀM CHÍNH ============
        // ===============================

        private void LoadDSKhachHang()
        {
            dgvKhachHang.DataSource = bulKhachHang.LayDanhSachKhachHang();
        }


        private void SetEnable(bool value)
        {
            txtTenKhachHang.Enabled = value;
            txtSDTKH.Enabled = value;
            txtEmailKH.Enabled = value;
            txtDiemTichLuy.Enabled = value;
            radNam.Enabled = value;
            radNu.Enabled = value;
            btnXacNhan.Enabled = value;
        }


        private void LamMoi()
        {
            txtMaKhachHang.Clear();
            txtTenKhachHang.Clear();
            txtSDTKH.Clear();
            txtEmailKH.Clear();
            txtDiemTichLuy.Clear();
            radNam.Checked = false;
            radNu.Checked = false;
        }
        

        
        private void Frm_KhachHang_Load(object sender, EventArgs e)
        {

        }

        //hàm nút thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            LamMoi();
            SetEnable(true);
            chucNang = "them";

            // Sinh mã KH tự động
            string maCuoi = bulKhachHang.LayMKHCuoi();
            string maMoi = "KH001";

            if (!string.IsNullOrEmpty(maCuoi))
            {
                int stt = int.Parse(maCuoi.Substring(2)) + 1;
                maMoi = "KH" + stt.ToString("D3");
            }

            txtMaKhachHang.Text = maMoi;
            txtDiemTichLuy.Text = "0";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần chỉnh sửa!");
                return;
            }
            SetEnable(true);
            chucNang = "sua";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            int maKH = MaKh;
            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (bulKhachHang.XoaKhachHang(maKH))
                {
                    MessageBox.Show("Đã xóa (ẩn) khách hàng thành công!");
                    LoadDSKhachHang();
                    LamMoi();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại!");
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenKhachHang.Text) || string.IsNullOrEmpty(txtSDTKH.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            string khid = txtMaKhachHang.Text;
            string hoTen = txtTenKhachHang.Text;
            string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
            string dienThoai = txtSDTKH.Text;
            string email = txtEmailKH.Text;
            string trangThai = "0";
            int diem = string.IsNullOrEmpty(txtDiemTichLuy.Text) ? 0 : int.Parse(txtDiemTichLuy.Text);

            DTO_KhachHang kh = new DTO_KhachHang(khid, hoTen, gioiTinh, dienThoai, email, trangThai, diem);

            if (chucNang == "them")
            {
                if (bulKhachHang.ThemKhachHang(kh))
                    MessageBox.Show("Thêm khách hàng thành công!");
                else
                    MessageBox.Show("Thêm khách hàng thất bại!");
            }
            else if (chucNang == "sua")
            {
                kh.MaKH = MaKh;
                if (bulKhachHang.SuaKhachHang(kh))
                    MessageBox.Show("Cập nhật khách hàng thành công!");
                else
                    MessageBox.Show("Cập nhật khách hàng thất bại!");
            }

            LoadDSKhachHang();
            LamMoi();
            SetEnable(false);
            chucNang = "";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            SetEnable(false);
            chucNang = "";
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                MaKh = int.Parse(row.Cells["MaKH"].Value?.ToString());
                txtMaKhachHang.Text = row.Cells["KHID"].Value?.ToString();
                txtTenKhachHang.Text = row.Cells["HoTen"].Value?.ToString();
                txtSDTKH.Text = row.Cells["DienThoai"].Value?.ToString();
                txtEmailKH.Text = row.Cells["Email"].Value?.ToString();
                txtDiemTichLuy.Text = row.Cells["DiemTichLuy"].Value?.ToString();

                string gioiTinh = row.Cells["GioiTinh"].Value?.ToString();
                radNam.Checked = gioiTinh == "Nam";
                radNu.Checked = gioiTinh == "Nữ";
            }
            SetEnable(false);

        }
    }
}

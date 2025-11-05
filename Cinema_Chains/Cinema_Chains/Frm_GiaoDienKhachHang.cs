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
    public partial class Frm_GiaoDienKhachHang : Form
    {
        private readonly DTO_NhanVien nhanVien;
        public Frm_GiaoDienKhachHang(DTO_NhanVien nv)
        {
            InitializeComponent();
            nhanVien = nv;

        }

        private void OpenChildForm(Form childForm)
        {
            panelMain.Controls.Clear();

            childForm.TopLevel = false;                           
            childForm.FormBorderStyle = FormBorderStyle.None;     
            childForm.Dock = DockStyle.Fill;                    

            // Thêm vào panel
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void Frm_GiaoDienKhachHang_Load(object sender, EventArgs e)
        {
            lbTenNV.Text = "Nhân viên: " + nhanVien.HoTen;
            lbTenRap.Text = "Rạp: " + nhanVien.TenRap;

            if (nhanVien.ChucVu == "Nhân viên kho")
            {
                btnNhapHang.Enabled = true;
                btnNhapHang.BackColor = Color.LightGreen;
                OpenChildForm(new Frm_NhapHang(nhanVien));
            }

            if (nhanVien.ChucVu == "Nhân viên bán vé")
            {
                btnHome.BackColor = Color.LightGreen;
                btnHome.Enabled = true;
                OpenChildForm(new Frm_HienThiDSPhim(nhanVien));
            }
        }


        public class Phim
        {
            public string TenPhim { get; set; }
            public Image HinhAnh { get; set; }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnDoAn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_DoAnNuocUong());
        }


        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnKho_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_QuanLyMatHang());

        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_NhapHang(nhanVien));
        }

        private void btnBangluong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_BangLuong());
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Frm_HienThiDSPhim(nhanVien));
        }
    }
}

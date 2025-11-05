using BUL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Cinema_Chains
{
    public partial class Frm_NhanVien : Form
    {
        private BUS_NhanVien busNV = new BUS_NhanVien();
        private string action = "";

        public Frm_NhanVien()
        {
            InitializeComponent();
        }

        private void Frm_NhanVien_Load(object sender, EventArgs e)
        {

            LoadData();
            LoadChucVu();
            LockInput();
            LoadComboRap();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = busNV.GetDanhSachNhanVien();
            dgvNhanVien.Columns["MaNV"].Visible = false;
            dgvNhanVien.Columns["TrangThai"].Visible = false;
        }

        private void LoadComboRap()
        {
            cboRap.DataSource = busNV.LayDanhSachRap();
            cboRap.DisplayMember = "TenRap";
            cboRap.ValueMember = "MaRap";
        }

        private void LoadChucVu()
        {
            var list = new List<object>()
            {
                new { Value = 2, Text = "Kế toán" },
                new { Value = 1, Text = "Nhân viên bán vé" },
                new { Value = 0, Text = "Nhân viên kho" }
            };

            cboChucVu.DataSource = list;
            cboChucVu.DisplayMember = "Text";
            cboChucVu.ValueMember = "Value";
            cboChucVu.SelectedIndex = -1;
        }


        private void LockInput()
        {
            txtMaNhanVien.Enabled = false;
            txtHoTen.Enabled = false;
            cboChucVu.Enabled = false;  
            txtDienThoai.Enabled = false;   
            txtEmail.Enabled = false; 
            txtMatKhau.Enabled = false; 
            cboRap.Enabled = false;  
            btnXacNhan.Enabled = false;
        }

        private void UnlockInput()
        {
            txtMaNhanVien.Enabled = false;
            txtHoTen.Enabled = true;
            cboChucVu.Enabled = true;
            txtDienThoai.Enabled = true;
            txtEmail.Enabled = true;
            txtMatKhau.Enabled = true;
            cboRap.Enabled = true;
            btnXacNhan.Enabled = true;
        }

        private void ClearInput()
        {
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtMatKhau.Clear();
            cboChucVu.SelectedIndex = -1;
            cboRap.SelectedIndex = -1;
        }

        private DTO_NhanVien GetInput()
        {
            try
            {
                string id = txtMaNhanVien.Text.Trim();
                string hoTen = txtHoTen.Text.Trim();
                string chucVu = cboChucVu.Text.Trim();
                string dienThoai = txtDienThoai.Text.Trim();
                string email = txtEmail.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string trangThai = "Đang làm";
                int maRap = cboRap.SelectedValue != null ? (int)cboRap.SelectedValue : 0;

                // Regex kiểm tra hợp lệ
                Regex regexChu = new Regex(@"^[\p{L}\s]+$");
                Regex regexSo = new Regex(@"^[0-9]{9,11}$");
                Regex regexEmail = new Regex(@"^[\w\-\.]+@([\w\-]+\.)+[\w\-]{2,4}$");

                if (string.IsNullOrWhiteSpace(hoTen) || !regexChu.IsMatch(hoTen))
                {
                    MessageBox.Show("Họ tên không hợp lệ!");
                    txtHoTen.Focus();
                    return null;
                }

                if (!regexSo.IsMatch(dienThoai))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ!");
                    txtDienThoai.Focus();
                    return null;
                }

                if (!regexEmail.IsMatch(email))
                {
                    MessageBox.Show("Email không hợp lệ!");
                    txtEmail.Focus();
                    return null;
                }

                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    MessageBox.Show("Mật khẩu không được để trống!");
                    txtMatKhau.Focus();
                    return null;
                }
                string chucVuText = cboChucVu.Text;
                int ma = 0;
                if (action == "edit" && dgvNhanVien.SelectedRows.Count > 0)
                {
                    ma = (int)dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value;
                }
                DTO_NhanVien nv = new DTO_NhanVien
                {
                    MaNV = ma,
                    NVID = id,
                    HoTen = hoTen,
                    ChucVu = chucVuText,
                    DienThoai = dienThoai,
                    Email = email,
                    MatKhau = matKhau,
                    TrangThai = trangThai,
                    MaRap = maRap
                };

                return nv;
            }
            catch
            {
                MessageBox.Show("Dữ liệu nhập không hợp lệ!");
                return null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            UnlockInput();
            ClearInput();

            // Hiển thị mã tự động gợi ý
            txtMaNhanVien.Text = busNV.TaoMaNVIDTuDong();
            action = "add";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            UnlockInput();
            action = "edit";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            int ma = (int)dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value;
            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (busNV.Delete(ma))
                    MessageBox.Show("Xóa thành công!");
                else
                    MessageBox.Show("Xóa thất bại!");
                LoadData();
                ClearInput();
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            var nv = GetInput();
            if (nv == null) return;

            if (action == "add")
            {
                if (busNV.Insert(nv))
                    MessageBox.Show("Thêm nhân viên thành công!");
                else
                    MessageBox.Show("Thêm thất bại!");
            }
            else if (action == "edit")
            {
                if (dgvNhanVien.SelectedRows.Count > 0)
                    nv.MaNV = (int)dgvNhanVien.SelectedRows[0].Cells["MaNV"].Value;

                if (busNV.Update(nv))
                    MessageBox.Show("Cập nhật thành công!");
                else
                    MessageBox.Show("Cập nhật thất bại!");
            }

            action = "";
            LoadData();
            LockInput();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

      

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvNhanVien.Rows[e.RowIndex];
            try
            {
                txtMaNhanVien.Text = row.Cells["NVID"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                var chucVuValue = row.Cells["ChucVu"].Value;
                if (chucVuValue != null && chucVuValue != DBNull.Value)
                {
                    if (int.TryParse(chucVuValue.ToString(), out int val))
                    {
                        cboChucVu.SelectedValue = val;
                    }
                    else
                    {
                        
                        cboChucVu.Text = chucVuValue.ToString();
                    }
                }
                else
                {
                    cboChucVu.SelectedIndex = -1;
                }
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                cboRap.Text = row.Cells["TenRap"].Value.ToString();
            }
            catch { }
        }

       
    }
}

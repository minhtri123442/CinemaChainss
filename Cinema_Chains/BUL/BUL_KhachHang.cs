using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_KhachHang
    {
        private readonly DAL_KhachHang dalKhachHang = new DAL_KhachHang();

        // Lấy danh sách khách hàng (chỉ những khách hàng đang hoạt động)
        public List<DTO_KhachHang> LayDanhSachKhachHang()
        {
            return dalKhachHang.LayDanhSachKhachHang();
        }

        // Thêm khách hàng mới
        public bool ThemKhachHang(DTO_KhachHang kh)
        {
            // Nếu chưa truyền trạng thái, gán mặc định là "0"
            if (string.IsNullOrEmpty(kh.TrangThai))
                kh.TrangThai = "0";
            return dalKhachHang.ThemKhachHang(kh);
        }

        // Cập nhật thông tin khách hàng
        public bool SuaKhachHang(DTO_KhachHang kh)
        {
            return dalKhachHang.SuaKhachHang(kh);
        }

        // Xóa mềm khách hàng (đặt TrangThai = "1")
        public bool XoaKhachHang(int maKH)
        {
            return dalKhachHang.XoaKhachHang(maKH);
        }

        // Lấy mã KH cuối cùng trong bảng (dùng để sinh KHID mới)
        public string LayMKHCuoi()
        {
            return dalKhachHang.LayMKHCuoi();
        }
    }
}


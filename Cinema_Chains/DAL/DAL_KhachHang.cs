using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_KhachHang
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // Lấy danh sách khách hàng (chỉ lấy khách hàng chưa bị xóa)
        public List<DTO_KhachHang> LayDanhSachKhachHang()
        {
            var query = from kh in db.KhachHangs
                        where kh.TRANGTHAI == "0"
                        select new DTO_KhachHang
                        {
                            MaKH = kh.MaKH,
                            KHID = kh.KHID,
                            HoTen = kh.HoTen,
                            GioiTinh = kh.GioiTinh,
                            DienThoai = kh.DienThoai,
                            Email = kh.Email,
                            TrangThai = kh.TRANGTHAI,
                            DiemTichLuy = kh.DiemTichLuy ?? 0
                        };
            return query.ToList();
        }

        // Thêm khách hàng mới
        public bool ThemKhachHang(DTO_KhachHang khach)
        {
            try
            {
                var kh = new KhachHang
                {
                    KHID = khach.KHID,
                    HoTen = khach.HoTen,
                    GioiTinh = khach.GioiTinh,
                    DienThoai = khach.DienThoai,
                    Email = khach.Email,
                    TRANGTHAI = khach.TrangThai ?? "0", // mặc định là bình thường
                    DiemTichLuy = khach.DiemTichLuy
                };

                db.KhachHangs.InsertOnSubmit(kh);
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Cập nhật thông tin khách hàng
        public bool SuaKhachHang(DTO_KhachHang khach)
        {
            try
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.MaKH == khach.MaKH && x.TRANGTHAI == "0");
                if (kh == null) return false;

                kh.KHID = khach.KHID;
                kh.HoTen = khach.HoTen;
                kh.GioiTinh = khach.GioiTinh;
                kh.DienThoai = khach.DienThoai;
                kh.Email = khach.Email;
                kh.TRANGTHAI = khach.TrangThai;
                kh.DiemTichLuy = khach.DiemTichLuy;

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Xóa mềm khách hàng (chuyển trạng thái thành '1')
        public bool XoaKhachHang(int maKH)
        {
            try
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.MaKH == maKH && x.TRANGTHAI == "0");
                if (kh == null) return false;

                kh.TRANGTHAI = "1"; // đánh dấu là đã xóa
                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Hàm tự động lấy mã KH cuối cùng
        public string LayMKHCuoi()
        {
            var kh = db.KhachHangs.OrderByDescending(p => p.MaKH).FirstOrDefault();
            return kh?.KHID;
        }
    }
}

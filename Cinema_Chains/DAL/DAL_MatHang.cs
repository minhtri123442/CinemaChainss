using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_MatHang
    {

        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // ===========================================================
        // Sửa mặt hàng
        // ===========================================================
        public bool SuaMatHang(DTO_MatHang matHang)
        {
            try
            {
                var mh = db.MatHangs.FirstOrDefault(m => m.MaHang == matHang.MaHang);
                if (mh == null) return false;

                mh.MHID = matHang.MHID;
                mh.TenHang = matHang.TenHang;
                mh.LoaiHang = matHang.LoaiHang;
                mh.DonVi = matHang.DonVi;
                mh.GiaNhap = matHang.GiaNhap;
                mh.GiaBan = matHang.GiaBan;
                mh.GhiChu = matHang.GhiChu;
                mh.HinhAnh = matHang.HinhAnh;
                mh.TrangThai = matHang.TrangThai;

                db.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ===========================================================
        // Xóa mặt hàng mới
        // ===========================================================
        public bool XoaMatHang(int maHang)
        {
            // Kiểm tra mặt hàng có đang được dùng ở các bảng khác không
            bool daSuDung =
                db.ChiTietCombos.Any(x => x.MaHang == maHang) ||
                db.ChiTietHoaDonDoAns.Any(x => x.MaHang == maHang) ||
                db.ChiTietPhieuNhaps.Any(x => x.MaHang == maHang);

            // Kiểm tra mặt hàng trong kho
            var tonKho = db.Khos.FirstOrDefault(x => x.MaHang == maHang);

            if (tonKho == null) // kiểm tra nếu hàng không tồn kho ... 
            {
                //và không dùng ở đâu hết thì Xóa dữ liệu
                if (!daSuDung)
                {
                    var matHang = db.MatHangs.FirstOrDefault(x => x.MaHang == maHang);
                    if (matHang != null)
                    {
                        db.MatHangs.DeleteOnSubmit(matHang);
                        db.SubmitChanges();
                        return true;
                    }
                }
                else // mặt hàng đã từng sử dụng thì ẩn
                {
                    var matHang = db.MatHangs.FirstOrDefault(x => x.MaHang == maHang);
                    if (matHang != null)
                    {
                        matHang.TrangThai = 0;
                        db.SubmitChanges();
                        return true;
                    }
                }
            }
            return false;
        }


        // ===========================================================
        // Thêm mặt hàng mới
        // ===========================================================
        public bool ThemMatHang(DTO_MatHang mh)
        {
            try
            {
                MatHang m = new MatHang
                {
                    MHID = mh.MHID,
                    TenHang = mh.TenHang,
                    LoaiHang = mh.LoaiHang,
                    DonVi = mh.DonVi,
                    GiaNhap = mh.GiaNhap,
                    GiaBan = mh.GiaBan,
                    GhiChu = mh.GhiChu,
                    HinhAnh = mh.HinhAnh,
                    TrangThai = 1
                };
                db.MatHangs.InsertOnSubmit(m);
                db.SubmitChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thêm mặt hàng: " + ex.Message);
                return false;
            }
        }


        // ===========================================================
        // Lấy tất cả mặt hàng
        // ===========================================================
        public List<MatHang> LayDanhSachMatHang()
        {
            return db.MatHangs.ToList();
        }

        // ===========================================================
        // Lấy mặt hàng đang sử dụng
        // ===========================================================
        public List<MatHang> LayDanhSachMatHangHoatDong()
        {
            return db.MatHangs
                     .Where(x => x.TrangThai == 1)
                     .ToList();
        }


        // ===========================================================
        // Mã tự động
        // ===========================================================
        public string TaoMaMatHangTuDong()
        {
            var list = db.MatHangs.OrderByDescending(m => m.MaHang).ToList();

            if (list == null || list.Count == 0)
                return "MH001";

            // lấy mã cuối cùng
            string lastID = list.First().MHID;
            int so = int.Parse(lastID.Substring(2));

            return "MH" + (so + 1).ToString("D3");
        }
    }
}

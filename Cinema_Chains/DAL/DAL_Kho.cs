using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_Kho
    {
        private readonly Cinema_ChainsDataContext db = dal_KetNoi.GetDataContext();

        // ===========================================
        // Lấy danh sách toàn bộ kho
        // ===========================================
        public List<DTO_QuanLyKho> LayDanhSachKhoTheoRap(int maRap)
        {
            var ds = db.sp_LayDanhSachKhoTheoRap(maRap).Select(k => new DTO_QuanLyKho
            {
                MaKho = k.MaKho,
                KID = k.KID,
                MaRap = k.MaRap,
                TenRap = k.TenRap,
                MaHang = k.MaHang,
                TenHang = k.TenHang,
                GiaBan = k.GiaBan,
                SoLuongTon = k.SoLuongTon
            }).ToList();

            return ds;
        }

        // ===========================================
        // Xóa 1 kho theo mã
        // ===========================================
        public bool XoaKho(int maKho)
        {
            try
            {
                db.sp_XoaKho(maKho);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa kho: " + ex.Message);
                return false;
            }
        }

        // ===========================================
        // Tìm kiếm kho theo tên hàng, số lượng, giá bán
        // ===========================================
        public List<DTO_QuanLyKho> TimKiemKho(int maRap, string tenHang = null)
        {
            var ds = db.sp_TimKiemKho(maRap, tenHang)
                       .Select(k => new DTO_QuanLyKho
                       {
                           MaKho = k.MaKho,
                           KID = k.KID,
                           MaRap = k.MaRap,
                           TenRap = k.TenRap,
                           MaHang = k.MaHang,
                           TenHang = k.TenHang,
                           GiaBan = k.GiaBan,
                           SoLuongTon = k.SoLuongTon
                       }).ToList();

            return ds;
        }
    }
}

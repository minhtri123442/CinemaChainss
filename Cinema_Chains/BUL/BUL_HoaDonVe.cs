using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class BUL_HoaDonVe
    {
        DAL_HoaDonVe dal = new DAL_HoaDonVe();

        public bool XoaHoaDonVe(int maHDVe)
        {
            return dal.XoaHoaDonVe(maHDVe);
        }

        public int ThemHoaDonVe(DTO_HoaDonVe hd)
        {
            return dal.ThemHoaDonVe(hd);
        }

        public string SinhMaHoaDonTuDong()
        {
            return dal.SinhMaHoaDonTuDong();
        }

        public List<DTO_HoaDonVe> LayDanhSachHoaDonTheoNhanVienVaLichChieu(int maNV, int maLichChieu)
        {
            return dal.LayDanhSachHoaDonTheoNhanVienVaLichChieu(maNV, maLichChieu);
        }
    }
}

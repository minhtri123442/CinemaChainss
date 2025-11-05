using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUL
{
    public class bul_MatHang
    {
        private readonly DAL_MatHang dal = new DAL_MatHang();
        public List<MatHang> LayDanhSachMatHang()
        {
            return dal.LayDanhSachMatHang();
        }
    }
}

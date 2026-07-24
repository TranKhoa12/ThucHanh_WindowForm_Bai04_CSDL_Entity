using System;
using System.Collections.Generic;
using System.Text;

namespace Bai04_CSDL_Entity.Models
{
    public class SinhVien
    {
        public int Id { get; set; }
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public double? DiemTB { get; set; }

        // Khóa ngoại (Foreign Key) trỏ tới Khoa
        public int KhoaId { get; set; } // Cột lưu Id của Khoa

        // Navigation property – EF Core dùng để nối hai bảng
        public Khoa? Khoa { get; set; }
    }
}

using Bai04_CSDL_Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai04_CSDL_Entity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LayDanhSachSinhVien();
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listStudent = db.SinhViens.Include(sv => sv.Khoa).ToList();
                dgvSinhVien.Rows.Clear();
                foreach (var item in listStudent)
                {
                    dgvSinhVien.Rows.Add(item.Id, item.MaSV, item.HoTen, item.NgaySinh,
                                item.GioiTinh, item.Khoa.TenKhoa, item.DiemTB);

                }
                lblTongSo.Text = $" {db.SinhViens.Count()}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

    }
}

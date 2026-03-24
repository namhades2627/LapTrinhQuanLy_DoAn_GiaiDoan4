using ClosedXML.Excel;
using QuanLyCuaHangSach.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangSach.Forms
{
    public partial class frmHoaDon : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            dgvHoaDon.AutoGenerateColumns = false;


            var listHoaDon = context.HoaDon.Select(hd => new DanhSachHoaDon
            {
                ID = hd.ID,
                MaHD = hd.MaHD,
                NhanVienID = hd.NhanVienID,
                NhanVien = hd.NhanVien.HoTen,
                KhachHangID = hd.KhachHangID,
                KhachHang = hd.KhachHang.HoTen,
                NgayLap = hd.NgayLap,
                TongTien = hd.HoaDon_ChiTiet.Sum(ct => (double?)(ct.SoLuong * ct.DonGia)) ?? 0,
                ChiTiet = "Xem / Sửa chi tiết"
            }).OrderByDescending(hd => hd.NgayLap).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = listHoaDon;
            dgvHoaDon.DataSource = bs;
        }
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem/sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["colID"].Value);

            frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(idHD);
            frm.ShowDialog();

            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận xóa toàn bộ hóa đơn này? Các chi tiết sách đã mua trong hóa đơn cũng sẽ bị xóa theo!", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                int idHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["colID"].Value);
                HoaDon hd = context.HoaDon.Find(idHD);

                if (hd != null)
                {
                    try
                    {

                        var chiTiet = context.HoaDon_ChiTiet.Where(c => c.HoaDonID == idHD).ToList();
                        if (chiTiet.Count > 0)
                        {
                            context.HoaDon_ChiTiet.RemoveRange(chiTiet);
                        }

                        context.HoaDon.Remove(hd);
                        context.SaveChanges();

                        MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo");
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet();
            frm.ShowDialog();

            LoadData();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = "DuLieuHoaDon_ChiTiet.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // ==========================================
                        // SHEET 1: HÓA ĐƠN (Lấy thẳng từ lưới giao diện)
                        // ==========================================
                        var sheetHD = workbook.Worksheets.Add("HoaDon");
                        var listHD = (List<DanhSachHoaDon>)((BindingSource)dgvHoaDon.DataSource).DataSource;

                        var dataHD = listHD.Select(hd => new {
                            MaHoaDon = hd.MaHD ?? hd.ID.ToString(), // Mã an toàn
                            NhanVien = hd.NhanVien,
                            KhachHang = hd.KhachHang,
                            NgayLap = hd.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                            TongTien = Convert.ToDouble(hd.TongTien) // Ép kiểu an toàn
                        }).ToList();

                        sheetHD.Cell(1, 1).InsertTable(dataHD);
                        sheetHD.Columns().AdjustToContents();

                        // ==========================================
                        // SHEET 2: CHI TIẾT HÓA ĐƠN (Lấy từ Database)
                        // ==========================================
                        var sheetCT = workbook.Worksheets.Add("HoaDon_ChiTiet");

                        // Bước 1: Lấy dữ liệu thô (chưa tính toán) về RAM để tránh lỗi SQL Int16/Int32
                        var rawChiTiet = context.HoaDon_ChiTiet.Select(c => new {
                            c.HoaDonID,
                            TenSach = c.Sach.TenSach,
                            c.SoLuong,
                            c.DonGia
                        }).ToList();

                        // Bước 2: Ép kiểu và tính Thành Tiền bằng C# (Cực kỳ an toàn)
                        var dataCT = rawChiTiet.Select(c => new {
                            MaHoaDon = c.HoaDonID.ToString(),
                            TenSach = c.TenSach,
                            SoLuong = Convert.ToInt32(c.SoLuong),
                            DonGia = Convert.ToDouble(c.DonGia),
                            ThanhTien = Convert.ToDouble(c.SoLuong) * Convert.ToDouble(c.DonGia)
                        }).ToList();

                        sheetCT.Cell(1, 1).InsertTable(dataCT);
                        sheetCT.Columns().AdjustToContents();

                        // Lưu file
                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất dữ liệu ra excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

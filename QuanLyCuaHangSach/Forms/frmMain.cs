using QuanLyCuaHangSach.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangSach.Forms
{
    public partial class frmMain : Form
    {
        QLCHSDbContext context = new QLCHSDbContext();
        frmTheLoai theLoai = null;
        frmNhaXuatBan nhaXuatBan = null;
        frmSach sach = null;
        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmHoaDon hoaDon = null;
        frmLogin dangNhap = null;
        string hoTenNhanVien = "";
        public frmMain()
        {
            InitializeComponent();
        }

        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmLogin();
            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tendangNhap = dangNhap.txtTaiKhoan.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                if (tendangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTaiKhoan.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var nhanVien = context.NhanVien.Where(r => r.TaiKhoan == tendangNhap).SingleOrDefault();
                    if (nhanVien == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTaiKhoan.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BCrypt.Net.BCrypt.Verify(matKhau, nhanVien.MatKhau))
                        {
                            hoTenNhanVien = nhanVien.HoTen;
                            MessageBox.Show("Đăng nhập thành công! Chào mừng " + hoTenNhanVien + " quay trở lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (nhanVien.ChucVu == "Quản lý")
                            {
                                hoTenNhanVien = nhanVien.HoTen;
                                QuyenQuanLy();
                            }
                            else if (nhanVien.ChucVu == "Nhân viên")
                            {
                                hoTenNhanVien = nhanVien.HoTen;
                                QuyenNhanVien();
                            }
                            else
                            {
                                ChuaDangNhap();
                            }
                        }
                        else
                        {
                            //MessageBox.Show("Mật khẩu trong DB là: " + nhanVien.MatKhau);
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }

        public void ChuaDangNhap()
        {

            mnuDangNhap.Enabled = true;

            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;
            mnuTheLoai.Enabled = false;
            mnuNXB.Enabled = false;
            mnuSach.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;
            mnuBaoCao.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập.";
        }

        public void QuyenQuanLy()
        {

            mnuDangNhap.Enabled = false;

            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuTheLoai.Enabled = true;
            mnuNXB.Enabled = true;
            mnuSach.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuBaoCao.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;
        }

        public void QuyenNhanVien()
        {

            mnuDangNhap.Enabled = false;

            mnuTheLoai.Enabled = false;
            mnuNXB.Enabled = false;
            mnuSach.Enabled = false;
            mnuNhanVien.Enabled = false;

            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuBaoCao.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoTenNhanVien;
        }
        private void frmMain_Load(object sender, EventArgs e)
        {          
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuSach_Click(object sender, EventArgs e)
        {
            if (sach == null || sach.IsDisposed)
            {
                sach = new frmSach();
                sach.MdiParent = this;
                sach.Show();
            }
            else
            {
                sach.Activate();
            }
        }

        private void mnuTheLoai_Click(object sender, EventArgs e)
        {
            if (theLoai == null || theLoai.IsDisposed)
            {
                theLoai = new frmTheLoai();
                theLoai.MdiParent = this;
                theLoai.Show();
            }
            else theLoai.Activate();
        }

        private void mnuNXB_Click(object sender, EventArgs e)
        {
            if (nhaXuatBan == null || nhaXuatBan.IsDisposed)
            {
                nhaXuatBan = new frmNhaXuatBan();
                nhaXuatBan.MdiParent = this;
                nhaXuatBan.Show();
            }
            else nhaXuatBan.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                khachHang = new frmKhachHang();
                khachHang.MdiParent = this;
                khachHang.Show();
            }
            else khachHang.Activate();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {

            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else nhanVien.Activate();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDon == null || hoaDon.IsDisposed)
            {
                hoaDon = new frmHoaDon();
                hoaDon.MdiParent = this;
                hoaDon.Show();
            }
            else hoaDon.Activate();
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {

            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://nhasachphuongnam.com";
            Process.Start(info);
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
            DangNhap();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bt4
{
    public partial class Form1 : Form
    {
        // Danh sách sinh viên
        private List<SinhVien> danhSachSV = new List<SinhVien>();

        // Biến đánh dấu đang sửa hay thêm mới
        private bool isEditing = false;
        private int currentEditIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Khởi tạo dữ liệu mẫu (nếu cần)
            LoadSampleData();

            // Cập nhật lưới và thanh trạng thái
            UpdateDataGridView();
            UpdateStatus();
        }

        private void LoadSampleData()
        {
            danhSachSV.Add(new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn A", GioiTinh = "Nam", DiemTB = 8.5, ChuyenNganh = "QTKD" });
            danhSachSV.Add(new SinhVien { MaSV = "SV002", HoTen = "Trần Thị B", GioiTinh = "Nữ", DiemTB = 9.0, ChuyenNganh = "CNTT" });
            danhSachSV.Add(new SinhVien { MaSV = "SV003", HoTen = "Lê Văn C", GioiTinh = "Nam", DiemTB = 7.5, ChuyenNganh = "Kế Toán" });
        }

        private void UpdateDataGridView()
        {
            dgvSinhVien.Rows.Clear();
            foreach (var sv in danhSachSV)
            {
                dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.GioiTinh, sv.DiemTB.ToString("F1"), sv.ChuyenNganh);
            }
        }

        private void UpdateStatus()
        {
            int nam = danhSachSV.Count(s => s.GioiTinh == "Nam");
            int nu = danhSachSV.Count(s => s.GioiTinh == "Nữ");
            lblTongNam.Text = $"Tổng SV Nam: {nam}";
            lblTongNu.Text = $"Nữ: {nu}";
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ Tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            double diemTB = 0;
            if (!double.TryParse(txtDiemTB.Text, out diemTB) || diemTB < 0 || diemTB > 10)
            {
                MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string chuyenNganh = cboChuyenNganh.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(chuyenNganh))
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditing)
            {
                // Cập nhật sinh viên
                danhSachSV[currentEditIndex] = new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    GioiTinh = gioiTinh,
                    DiemTB = diemTB,
                    ChuyenNganh = chuyenNganh
                };
                isEditing = false;
                currentEditIndex = -1;
                btnThemSua.Text = "Thêm / Sửa";
            }
            else
            {
                // Thêm sinh viên mới
                // Kiểm tra trùng mã SV
                if (danhSachSV.Any(s => s.MaSV == maSV))
                {
                    MessageBox.Show("Mã SV đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                danhSachSV.Add(new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    GioiTinh = gioiTinh,
                    DiemTB = diemTB,
                    ChuyenNganh = chuyenNganh
                });
            }

            // Làm sạch form
            ClearForm();
            UpdateDataGridView();
            UpdateStatus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvSinhVien.SelectedRows[0];
            string maSV = selectedRow.Cells["colMaSV"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên mã {maSV}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                danhSachSV.RemoveAll(s => s.MaSV == maSV);
                ClearForm();
                UpdateDataGridView();
                UpdateStatus();
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSinhVien.Rows[e.RowIndex];
                string maSV = row.Cells["colMaSV"].Value.ToString();
                string hoTen = row.Cells["colHoTen"].Value.ToString();
                string gioiTinh = row.Cells["colGioiTinh"].Value.ToString();
                string diemTB = row.Cells["colDiemTB"].Value.ToString();
                string chuyenNganh = row.Cells["colKhoa"].Value.ToString();

                txtMaSV.Text = maSV;
                txtHoTen.Text = hoTen;
                txtDiemTB.Text = diemTB;
                cboChuyenNganh.SelectedItem = chuyenNganh;
                rdoNam.Checked = gioiTinh == "Nam";
                rdoNu.Checked = gioiTinh == "Nữ";

                // Đánh dấu đang sửa
                isEditing = true;
                currentEditIndex = e.RowIndex;
                btnThemSua.Text = "Cập Nhật";
            }
        }

        private void ClearForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            cboChuyenNganh.SelectedIndex = -1;
            rdoNam.Checked = true;
            isEditing = false;
            currentEditIndex = -1;
            btnThemSua.Text = "Thêm / Sửa";
        }
    }

    // Lớp mô tả sinh viên
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public double DiemTB { get; set; }
        public string ChuyenNganh { get; set; }
    }
}
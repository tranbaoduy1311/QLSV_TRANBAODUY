using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Linq;

namespace quanly
{
    // 1. Đối tượng Sinh Viên
    public class Student
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string NgaySinh { get; set; }
        public string Lop { get; set; }
    }

    // 2. Đối tượng Môn Học
    public class Subject
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public int SoTinChi { get; set; }
    }

    public partial class Form1 : Form
    {
        // Thành phần giao diện chính
        Panel panelSidebar, panelHeader, panelContent;
        Label lblTitle;
        Color primaryColor = Color.FromArgb(31, 30, 68);

        // Dữ liệu cho Sinh Viên
        BindingList<Student> listSinhVien = new BindingList<Student>();
        TextBox txtMaSV, txtHoTen, txtNgaySinh, txtLop;
        DataGridView dgvStudents;

        // Dữ liệu cho Môn Học
        BindingList<Subject> listMonHoc = new BindingList<Subject>();
        TextBox txtMaMon, txtTenMon, txtSoTinChi;
        DataGridView dgvSubjects;

        public Form1()
        {
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Trường Học";
            this.Font = new Font("Segoe UI", 10);

            listSinhVien.Add(new Student { MaSV = "SV01", HoTen = "Nguyễn Văn An", NgaySinh = "20/10/2003", Lop = "CNTT01" });
            listMonHoc.Add(new Subject { MaMon = "CS01", TenMon = "Lập trình C#", SoTinChi = 3 });

            InitializeCustomComponents();
            ShowStudentManagement(); // Mặc định hiện trang Sinh viên
        }

        private void InitializeCustomComponents()
        {
            // SIDEBAR
            panelSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = primaryColor };
            this.Controls.Add(panelSidebar);

            Label lblLogo = new Label { Text = "MANAGEMENT", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Aqua, Height = 80, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top };
            panelSidebar.Controls.Add(lblLogo);

            AddMenuButton("Quản lý Sinh viên", 80, (s, e) => ShowStudentManagement());
            AddMenuButton("Quản lý Môn học", 135, (s, e) => ShowSubjectManagement());

            // HEADER
            panelHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            this.Controls.Add(panelHeader);

            lblTitle = new Label { Text = "QUẢN LÝ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = primaryColor, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0), Dock = DockStyle.Fill };
            panelHeader.Controls.Add(lblTitle);

            // CONTENT
            panelContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 245, 245) };
            this.Controls.Add(panelContent);
            panelContent.BringToFront();
        }

        // ================= TRANG SINH VIÊN  =================
        private void ShowStudentManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "DANH SÁCH SINH VIÊN";

            GroupBox gbInput = new GroupBox { Text = "Thông tin Sinh viên", Location = new Point(20, 10), Size = new Size(820, 160), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            txtMaSV = CreateInput(gbInput, "Mã SV:", 35, 25);
            txtNgaySinh = CreateInput(gbInput, "Ngày sinh:", 85, 25);
            txtHoTen = CreateInput(gbInput, "Họ Tên:", 35, 330); 
            txtLop = CreateInput(gbInput, "Lớp:", 85, 330);

            Button btnAdd = CreateActionButton("Thêm SV", Color.ForestGreen, 660, 25);
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtMaSV.Text)) return;
                if (listSinhVien.Any(x => x.MaSV == txtMaSV.Text)) { MessageBox.Show("Trùng mã!"); return; }
                listSinhVien.Add(new Student { MaSV = txtMaSV.Text, HoTen = txtHoTen.Text, NgaySinh = txtNgaySinh.Text, Lop = txtLop.Text });
            };

            Button btnEdit = CreateActionButton("Sửa SV", Color.Orange, 660, 65);
            btnEdit.Click += (s, e) => {
                var sv = listSinhVien.FirstOrDefault(x => x.MaSV == txtMaSV.Text);
                if (sv != null) { sv.HoTen = txtHoTen.Text; sv.NgaySinh = txtNgaySinh.Text; sv.Lop = txtLop.Text; listSinhVien.ResetBindings(); }
            };

            Button btnDelete = CreateActionButton("Xóa SV", Color.Crimson, 660, 105);
            btnDelete.Click += (s, e) => {
                if (dgvStudents.CurrentRow != null) listSinhVien.Remove((Student)dgvStudents.CurrentRow.DataBoundItem);
            };

            gbInput.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            panelContent.Controls.Add(gbInput);

            dgvStudents = CreateDataGridView(20, 180, 820, 400);
            dgvStudents.DataSource = listSinhVien;
            dgvStudents.CellClick += (s, e) => {
                if (dgvStudents.CurrentRow != null)
                {
                    var sv = (Student)dgvStudents.CurrentRow.DataBoundItem;
                    txtMaSV.Text = sv.MaSV; txtHoTen.Text = sv.HoTen; txtNgaySinh.Text = sv.NgaySinh; txtLop.Text = sv.Lop;
                }
            };
            panelContent.Controls.Add(dgvStudents);
        }

        // ================= TRANG MÔN HỌC  =================
        private void ShowSubjectManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "QUẢN LÝ MÔN HỌC";

            GroupBox gbInput = new GroupBox { Text = "Thông tin Môn học", Location = new Point(20, 10), Size = new Size(820, 160), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            txtMaMon = CreateInput(gbInput, "Mã Môn:", 35, 25);
            txtSoTinChi = CreateInput(gbInput, "Số Tín Chỉ:", 85, 25);
            txtTenMon = CreateInput(gbInput, "Tên Môn:", 35, 330);

            Button btnAdd = CreateActionButton("Thêm Môn", Color.SteelBlue, 660, 25);
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtMaMon.Text)) return;
                int tc; int.TryParse(txtSoTinChi.Text, out tc);
                listMonHoc.Add(new Subject { MaMon = txtMaMon.Text, TenMon = txtTenMon.Text, SoTinChi = tc });
            };

            Button btnEdit = CreateActionButton("Sửa Môn", Color.Orange, 660, 65);
            btnEdit.Click += (s, e) => {
                var mh = listMonHoc.FirstOrDefault(x => x.MaMon == txtMaMon.Text);
                if (mh != null) { mh.TenMon = txtTenMon.Text; int.TryParse(txtSoTinChi.Text, out int tc); mh.SoTinChi = tc; listMonHoc.ResetBindings(); }
            };

            Button btnDelete = CreateActionButton("Xóa Môn", Color.Crimson, 660, 105);
            btnDelete.Click += (s, e) => {
                if (dgvSubjects.CurrentRow != null) listMonHoc.Remove((Subject)dgvSubjects.CurrentRow.DataBoundItem);
            };

            gbInput.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });
            panelContent.Controls.Add(gbInput);

            dgvSubjects = CreateDataGridView(20, 180, 820, 400);
            dgvSubjects.DataSource = listMonHoc;
            dgvSubjects.CellClick += (s, e) => {
                if (dgvSubjects.CurrentRow != null)
                {
                    var mh = (Subject)dgvSubjects.CurrentRow.DataBoundItem;
                    txtMaMon.Text = mh.MaMon; txtTenMon.Text = mh.TenMon; txtSoTinChi.Text = mh.SoTinChi.ToString();
                }
            };
            panelContent.Controls.Add(dgvSubjects);
        }

        // ================= CÁC HÀM HỖ TRỢ =================

        private TextBox CreateInput(Control parent, string labelText, int top, int left)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(left, top + 5), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Regular) };
            TextBox txt = new TextBox { Location = new Point(left + 85, top), Width = 150 }; 
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        private Button CreateActionButton(string text, Color color, int left, int top)
        {
            return new Button { Text = text, Size = new Size(130, 35), Location = new Point(left, top), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        }

        private DataGridView CreateDataGridView(int x, int y, int w, int h)
        {
            var dgv = new DataGridView { Location = new Point(x, y), Size = new Size(w, h), BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, RowHeadersVisible = false };
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = primaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersHeight = 35;
            return dgv;
        }

        private void AddMenuButton(string text, int top, EventHandler onClick)
        {
            Button btn = new Button { Text = "   " + text, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Size = new Size(220, 50), Location = new Point(0, top), Cursor = Cursors.Hand, Font = new Font("Segoe UI", 11) };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(50, 50, 90);
            btn.MouseLeave += (s, e) => btn.BackColor = primaryColor;
            if (onClick != null) btn.Click += onClick;
            panelSidebar.Controls.Add(btn);
        }
    }
}
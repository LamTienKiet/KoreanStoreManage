using KoreaStore.BUS;
using KoreaStore.DTO;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace KoreaStore
{
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Add("MaNV", "Mã NV");
            dataGridView1.Columns.Add("HoTen", "Họ Tên");
            dataGridView1.Columns.Add("Sdt", "SĐT");
            dataGridView1.Columns.Add("Chucvu", "Chức Vụ");
            dataGridView1.Columns.Add("CCCD", "CCCD");
            dataGridView1.Columns.Add("NgaySinh", "Ngày Sinh");
            dataGridView1.Columns.Add("GioiTinh", "Giới Tính");
            dataGridView1.Columns.Add("Salary", "Lương");

            // Gắn DataPropertyName để bind dữ liệu từ database
            dataGridView1.Columns["MaNV"].DataPropertyName = "MaNV";
            dataGridView1.Columns["HoTen"].DataPropertyName = "HoTen";
            dataGridView1.Columns["Sdt"].DataPropertyName = "Sdt";
            dataGridView1.Columns["Chucvu"].DataPropertyName = "Chucvu";
            dataGridView1.Columns["CCCD"].DataPropertyName = "CCCD";
            dataGridView1.Columns["NgaySinh"].DataPropertyName = "NgaySinh";
            dataGridView1.Columns["GioiTinh"].DataPropertyName = "GioiTinh";
            dataGridView1.Columns["Salary"].DataPropertyName = "Salary";

            // (Tùy chọn) căn giữa, tự động giãn cột cho đẹp
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;

            btnEdit.Visible = false;
            btnStop.Visible = false;
           

        }

        EmployeeService _employeeService = new EmployeeService();
        BindingList<Employee> _EmployeeList;

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            LoadCategories();



        }

        private Employee GetEmployeeFromInput()
        {
            // 1. Kiểm tra nhập thiếu thông tin
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtSDT.Text) ||
                string.IsNullOrWhiteSpace(txtCCCD.Text) ||
                string.IsNullOrWhiteSpace(txtNgaySinh.Text) ||
                string.IsNullOrWhiteSpace(txtSalary.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text) ||
                (!rdMale.Checked && !rdFemale.Checked))
            {
                MessageBox.Show(
                    "Vui lòng điền đầy đủ thông tin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return null;
            }

            // 2. Ràng buộc CCCD: đúng 10 chữ số
            if (!Regex.IsMatch(txtCCCD.Text.Trim(), @"^\d{10}$"))
            {
                MessageBox.Show(
                    "CCCD phải gồm đúng 10 chữ số!",
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                txtCCCD.Focus();
                return null;
            }

            // 3. Ràng buộc SĐT: đúng 10 chữ số
            if (!Regex.IsMatch(txtSDT.Text.Trim(), @"^\d{10}$"))
            {
                MessageBox.Show(
                    "Số điện thoại phải gồm đúng 10 chữ số!",
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                txtSDT.Focus();
                return null;
            }

            // 4. Kiểm tra ngày sinh
            if (!DateTime.TryParseExact(
                txtNgaySinh.Text.Trim(),
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime birthday))
            {
                MessageBox.Show("Ngày sinh không hợp lệ! Nhập dạng dd/MM/yyyy");
                txtNgaySinh.Focus();
                return null;
            }

            // 5. Kiểm tra lương
            if (!decimal.TryParse(txtSalary.Text.Trim(), out decimal salary))
            {
                MessageBox.Show("Lương phải là số!");
                txtSalary.Focus();
                return null;
            }

            // 6. Tạo object Employee
            return new Employee
            {
                MaNV = txtMaNV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                Sdt = txtSDT.Text.Trim(),
                Chucvu = comboBox1.Text.Trim(),
                CCCD = txtCCCD.Text.Trim(),
                NgaySinh = birthday,
                GioiTinh = rdMale.Checked ? "Nam" : "Nữ",
                Salary = salary
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Employee nv = GetEmployeeFromInput();
            if (nv == null) return;


            try
            {
                _employeeService.Add(nv);
                MessageBox.Show("Thêm nhân viên thành công!");

                LoadCategories();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

            Employee nv = GetEmployeeFromInput();
            if (nv == null) return;

            if (string.IsNullOrEmpty(nv.MaNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            try
            {
                _employeeService.Update(nv);
                MessageBox.Show("Cập nhật nhân viên thành công!");

                LoadCategories();
                ClearInputs();
                btnAdd.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }

        }



        public void LoadCategories()
        {
            // Lấy danh sách nhân viên từ service
            var list = _employeeService.GetAllNhanVien();

            // BindingList cho phép cập nhật trực tiếp vào DataGridView
            _EmployeeList = new BindingList<Employee>(list);

            // Gắn nguồn dữ liệu
            bindingSource1.DataSource = _EmployeeList;
            dataGridView1.DataSource = bindingSource1;

        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if (rdMale.Checked)
            {
                if (bindingSource1.Current is Employee employee)
                {
                    employee.GioiTinh = "Nam";
                }
            }
        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (rdFemale.Checked)
            {
                if (bindingSource1.Current is Employee employee)
                {
                    employee.GioiTinh = "Nữ";
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void dataGrid(object sender, DataGridViewCellEventArgs e)
        {
            btnEdit.Visible = true;
            btnAdd.Enabled = false;
            btnStop.Visible = true;

            if (bindingSource1.Current is Employee emp)
            {
                txtMaNV.Text = emp.MaNV;
                txtHoTen.Text = emp.HoTen;
                txtSDT.Text = emp.Sdt;
                comboBox1.Text = emp.Chucvu;
                txtCCCD.Text = emp.CCCD;
                txtNgaySinh.Text = emp.NgaySinh.ToString("dd/MM/yyyy");
                txtSalary.Text = emp.Salary?.ToString();

                rdMale.Checked = emp.GioiTinh == "Nam";
                rdFemale.Checked = emp.GioiTinh == "Nữ";
            }
        }

        private void ClearInputs()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtCCCD.Clear();
            txtNgaySinh.Clear();
            txtSalary.Clear();
            comboBox1.SelectedIndex = -1;

            rdMale.Checked = false;
            rdFemale.Checked = false;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string keyword = txtFind.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                LoadCategories();
                return;
            }

            var filtered = _EmployeeList.Where(emp =>
                // Mã nhân viên
                (!string.IsNullOrEmpty(emp.MaNV) && emp.MaNV.ToLower().Contains(keyword)) ||

                // Họ tên
                (!string.IsNullOrEmpty(emp.HoTen) && emp.HoTen.ToLower().Contains(keyword)) ||

                // Số điện thoại
                (!string.IsNullOrEmpty(emp.Sdt) && emp.Sdt.ToLower().Contains(keyword)) ||

                // Chức vụ
                (!string.IsNullOrEmpty(emp.Chucvu) && emp.Chucvu.ToLower().Contains(keyword)) ||

                // CCCD
                (!string.IsNullOrEmpty(emp.CCCD) && emp.CCCD.ToLower().Contains(keyword))


            ).ToList();

            bindingSource1.DataSource = new BindingList<Employee>(filtered);
            dataGridView1.DataSource = bindingSource1;

            if (filtered.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhân viên nào!");
            }


        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            ClearInputs();
            btnEdit.Visible = false;
            btnStop.Visible = false;
            MessageBox.Show("Đã hủy thao tác.");
        }

        private void txtCCCD_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCCCD_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}

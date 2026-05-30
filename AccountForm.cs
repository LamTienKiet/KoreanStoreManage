using KoreaStore.BUS;
using KoreaStore.DTO;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace KoreaStore
{
    public partial class AccountForm : Form
    {
        private readonly AccountService _accountService = new AccountService();
        private readonly EmployeeService _employeeService = new EmployeeService();
        private BindingList<Account> _accountList;

        public AccountForm()
        {
            InitializeComponent();
            InitGrid();
            SetAddMode();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            LoadRoleCombo();
            LoadEmployeeComboBox();
            LoadAccounts();
        }

        // ================= GRID =================
        private void InitGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AccountID",
                DataPropertyName = "AccountID",
                HeaderText = "ID"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaNV",
                DataPropertyName = "MaNV",
                HeaderText = "Mã NV"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Username",
                DataPropertyName = "Username",
                HeaderText = "Username"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Role",
                DataPropertyName = "Role",
                HeaderText = "Role"
            });

            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Status",
                DataPropertyName = "Status",
                HeaderText = "Active"
            });

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadAccounts()
        {
            var list = _accountService.GetAllTaiKhoan();
            _accountList = new BindingList<Account>(list);
            bindingSource1.DataSource = _accountList;
            dataGridView1.DataSource = bindingSource1;
        }

        // ================= COMBO =================
        private void LoadRoleCombo()
        {
            cbRole.Items.Clear();
            cbRole.Items.Add("Admin");
            cbRole.Items.Add("Staff");
        }

        private void LoadEmployeeComboBox()
        {
            var employees = _employeeService.GetAllNhanVien();
            var accounts = _accountService.GetAllTaiKhoan();

            var usedMaNV = accounts.Select(a => a.MaNV).ToList();
            var available = employees.Where(e => !usedMaNV.Contains(e.MaNV)).ToList();

            cbMaNV.DataSource = available;
            cbMaNV.DisplayMember = "HoTen";
            cbMaNV.ValueMember = "MaNV";
            cbMaNV.SelectedIndex = -1;
        }

        // ================= ADD =================
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Account acc = new Account
            {
                MaNV = cbMaNV.SelectedValue.ToString(),
                Username = txtUserName.Text.Trim(),
                Password = txtPassword.Text.Trim(), // ❗ KHÔNG HASH
                Role = cbRole.Text,
                Status = chkActive.Checked ? 1 : 0
            };

            _accountService.Add(acc);
            MessageBox.Show("Thêm tài khoản thành công");

            ReloadAll();
        }

        // ================= UPDATE =================
        private void btnUpAccount_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current is not Account acc) return;

            acc.Role = cbRole.Text;
            acc.Status = chkActive.Checked ? 1 : 0;

            _accountService.UpdateRoleStatus(acc);
            MessageBox.Show("Cập nhật thành công");

            ReloadAll();
            SetAddMode();
        }

        private void dataGridview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (bindingSource1.Current is not Account acc) return;

            SetEditMode();

            cbMaNV.SelectedValue = acc.MaNV;
            txtUserName.Text = acc.Username;
            txtPassword.Text = "********";
            cbRole.Text = acc.Role;
            chkActive.Checked = acc.Status == 1;
        }

        // ================= MODE =================
        private void SetAddMode()
        {
            btnAddAccount.Enabled = true;
            btnUpAccount.Enabled = false;
            btnUpAccount.Visible = false;
            btnStopEdit.Visible = false;

            cbMaNV.Enabled = true;
            txtUserName.Enabled = true;
            txtPassword.Enabled = true;

            ClearInput();
        }

        private void SetEditMode()
        {
            btnAddAccount.Enabled = false;
            btnUpAccount.Enabled = true;
            btnUpAccount.Visible = true;
            btnStopEdit.Visible = true;

            cbMaNV.Enabled = false;
            txtUserName.Enabled = false;
            txtPassword.Enabled = false;
        }

        private void btnStopEdit_Click(object sender, EventArgs e)
        {
            SetAddMode();
            LoadEmployeeComboBox();
        }

        // ================= UTILS =================
        private void ReloadAll()
        {
            LoadAccounts();
            LoadEmployeeComboBox();
            ClearInput();
        }

        private void ClearInput()
        {
            cbMaNV.SelectedIndex = -1;
            txtUserName.Clear();
            txtPassword.Clear();
            cbRole.SelectedIndex = -1;
            chkActive.Checked = false;
        }

        private bool ValidateInput()
        {
            if (cbMaNV.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                ClearInput();
                return false;
            }
            return true;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string key = txtFind.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(key))
            {
                // Nếu không nhập gì → load lại toàn bộ
                LoadAccounts();
                return;
            }

            var result = _accountService
                .GetAllTaiKhoan()
                .Where(a =>
                    a.MaNV.ToLower().Contains(key) ||
                    a.Username.ToLower().Contains(key))
                .ToList();

            if (result.Count == 0)
            {
                MessageBox.Show("Không tìm thấy tài khoản phù hợp!");
                return;
            }

            bindingSource1.DataSource = new BindingList<Account>(result);
        }
    }
}

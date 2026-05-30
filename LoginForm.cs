using KoreaStore.BUS;
using KoreaStore.DAO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static KoreaStore.DAO.Connection;

namespace KoreaStore
{

    public partial class LoginForm : Form
    {
        bool isPasswordVisible = false;

        public LoginForm()
        {
            InitializeComponent();



        }
        AccountService _accountService = new AccountService();

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            //1. Validate Input
            if (username == "")
            {
                MessageBox.Show("Vui lòng nhập Username");
                txtUserName.Focus();
                return;
            }

            if (password == "")
            {
                MessageBox.Show("Vui lòng nhập Password");
                txtPassword.Focus();
                return;
            }

            //2. Gọi service để kiểm tra user
            var user = _accountService.Login(username, password);

            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //3. Kiểm tra tài khoản có bị khóa không
            if (user.Status == 0)
            {
                MessageBox.Show("Tài khoản đã bị khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //4. Đăng nhập thành công
            MessageBox.Show("Đăng nhập thành công!");

            FormMain mainForm = new FormMain(user.Username, user.Role);
            mainForm.Show();

            this.Hide();
        }




        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUserName.Focus();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            if (txtUserName.Text == "")
            {
                errorProvider1.SetError(txtUserName, "Username không được để trống");
            }
            else
            {
                if (txtUserName.Text.Contains(" "))
                {
                    errorProvider1.SetError(txtUserName, "Username không được chứa khoảng trắng");
                }
                else
                {
                    errorProvider1.SetError(txtUserName, "");
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            if (txtPassword.Text.Length < 4)
            {
                errorProvider1.SetError(txtPassword, "Chiều dài mật khẩu phải lớn hơn 4");
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            
            if (isPasswordVisible)
            {
                // Đang mở → chuyển về ẩn mật khẩu
                txtPassword.UseSystemPasswordChar = true;
                pictureBox3.Image = Properties.Resources.icons8_eyes_64; // icon khóa
                isPasswordVisible = false;
            }
            else
            {
                // Đang ẩn → chuyển sang hiện mật khẩu
                txtPassword.UseSystemPasswordChar = false;
                pictureBox3.Image = Properties.Resources.icons8_eyes_64__1_; // icon mở khóa
                isPasswordVisible = true;
            }
        }
    }
}

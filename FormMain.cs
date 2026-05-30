using KoreaStore.BUS;
using System.Data;

namespace KoreaStore
{
    public partial class FormMain : Form
    {
        FoodTypeService _loaiMonAnService;
        FoodService _monAnService;


        public FormMain(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;
            this.WindowState = FormWindowState.Maximized;
            timer1.Enabled = true;
            toolStripStatusLabel3.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            toolStripStatusLabel1.Text = _role;
            LoadFormToPanel(new SellProduct());




        }
        string _username;
        string _role;

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            //lblWelcome.Text = "Welcome: " + _username + " (" + _role + ")";

            ApplyRolePermission();

        }


        private void ApplyRolePermission()
        {
            if (_role == "Staff")
            {

                btnNhanVien.Enabled = false;
                btnTaiKhoan.Enabled = false;
                btnThongKe.Enabled = false;

                MessageBox.Show("Bạn đang đăng nhập bằng quyền STAFF.\nMột số chức năng bị giới hạn!",
                   "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (_role != "Staff")
            {

            }



        }



        private void LoadFormToPanel(Form form)
        {
            panelContainer.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContainer.Controls.Add(form);
            form.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSellProduct_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new SellProduct());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new FormNhanVien());
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new AccountForm());
        }

        private void btnNguyenLieu_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new IngredientForm());
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new ManageProduct());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new StatisticalForm());
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            LoadFormToPanel(new InFormation());
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel3.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            this.Close();
            loginForm.Show();   
        }
    }
}


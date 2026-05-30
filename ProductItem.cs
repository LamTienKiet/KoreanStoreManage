using KoreaStore.DTO;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoreaStore
{
    public partial class ProductItem : UserControl
    {
        public Food FoodData;
        //public event EventHandler OnSelect;
        public Action<Food> OnSelect;

        public ProductItem()
        {
            InitializeComponent();
            this.Cursor = Cursors.Hand;

            // đăng ký click cho control và tất cả con bên trong
            this.Click += ProductItem_Click;
            //Do trong user control có nhiều control con nên ta phải đăng ký sự kiện click cho tất cả control con
            foreach (Control c in this.Controls)
            {
                c.Click += ProductItem_Click;
            }
        }
        
        private void ProductItem_Click(object sender, EventArgs e)
        {
            OnSelect?.Invoke(FoodData);     // gửi data về SellProduct
            
        }

        public void SetData(Food food)
        {
            FoodData = food;

            lblName.Text = food.TenMon;
            lblPrice.Text = food.Gia?.ToString("N0") + " đ";

            // ------- Load hình từ DB (VARBINARY) --------
            if (food.ImageData != null && food.ImageData.Length > 0)
            {
                picFood.Image = ByteArrayToImage(food.ImageData);
            }
            else
            {
                picFood.Image = null;
                // hoặc để null tùy bạn
            }
        }

        // Convert byte[] → Image
        private Image ByteArrayToImage(byte[] data)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(data))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }


        private void ProductItem_Load(object sender, EventArgs e)
        {

        }
        
    }
}

using KoreaStore.BUS;
using KoreaStore.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KoreaStore
{
    public partial class IngredientForm : Form
    {
        public IngredientForm()
        {
            InitializeComponent();
        }
        IngreService ingreService;
        IngreTypeService ingreTypeService;

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem item = listView1.SelectedItems[0];

            txtIngredientName1.Text = item.SubItems[0].Text;
            txtPrice.Text = item.SubItems[1].Text;
            rbUnitInStock.Text = item.SubItems[2].Text;

            // Load ảnh tương ứng
            //int index = item.Index;
            //picIngredient.Image = imageList1.Images[index];
        }
        

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Incredient_Load(object sender, EventArgs e)
        {
            listView1.LargeImageList = imageList1;
            listView1.SmallImageList = imageList3;
            listView1.View = View.LargeIcon;

            //picIngredient.SizeMode = PictureBoxSizeMode.StretchImage;
            ingreService = new IngreService();
            ingreTypeService = new IngreTypeService();

            LoadIngredientTypesToUI();
        }


        private void LoadIngredientTypesToUI()
        {
            List<IngredientType> ingretypelist = ingreTypeService.GetIngredientTypes();
            treeView1.Nodes.Clear();
            imageList2.Images.Clear();

            cbIngredientType.DataSource = ingretypelist;
            cbIngredientType.ValueMember = "IngredientTypeID";
            cbIngredientType.DisplayMember = "IngredientTypeName";

            if (ingretypelist == null || ingretypelist.Count == 0) return;

            foreach (IngredientType type in ingretypelist)
            {
                Image? img = GetImageFromBytes(type.Image);
                if (img != null)
                    imageList2.Images.Add(img);
                else
                    imageList2.Images.Add(Properties.Resources.canh_dep_han_quoc_6); // nếu bạn có ảnh default

                TreeNode parent = new TreeNode(type.IngredientTypeName);
                parent.Tag = type.IngredientTypeID;
                parent.ImageIndex = imageList2.Images.Count - 1;

                treeView1.Nodes.Add(parent);
            }
        }

        private void btnLarge_Click(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
            listView1.LargeImageList = imageList1;
            //LoadListView((int)cbIngredientType.SelectedValue);

        }

        //private void btnSmall_Click(object sender, EventArgs e)
        //{
        //    listView1.View = View.SmallIcon;
        //    listView1.SmallImageList = imageList3;
        //    //LoadListView((int)cbIngredientType.SelectedValue);
        //}

        private void btnDetail_Click(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            //LoadListView((int)cbIngredientType.SelectedValue);
        }

        public void LoadListView(int ingredientTypeId)
        {
            var list = ingreService.GetAllIngredientsById(ingredientTypeId);
            listView1.Items.Clear();
            imageList1.Images.Clear();  // reset image list để tránh lệch index

            if (list == null) return;

            int i = 0;

            foreach (var ing in list)
            {
                Image img = GetImageFromBytes(ing.Picture);
                if (img != null)
                    imageList1.Images.Add(img);
                else
                    imageList1.Images.Add(Properties.Resources.icons8_korea_64  );

                ListViewItem item = new ListViewItem(ing.IngredientName);
                item.SubItems.Add(ing.Price.ToString());
                item.SubItems.Add(ing.UnitInStock.ToString());

                item.Tag = ing.IngredientID;   // QUAN TRỌNG: Tag phải là IngredientID

                if (listView1.View != View.Details)
                    item.ImageIndex = i;

                listView1.Items.Add(item);
                i++;
            }

            listView1.Refresh();
        }

        // Chuyển Image thành byte array để lưu vào DB
        private byte[] ImageToByteArray(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        // Chuyển byte array thành Image để hiển thị
        private Image GetImageFromBytes(byte[] data)
        {
            if (data == null || data.Length == 0) return null;

            try
            {
                using (var ms = new MemoryStream(data))
                {
                    using (var img = Image.FromStream(ms))
                    {
                        return new Bitmap(img);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            IngredientType type = new IngredientType
            {
                IngredientTypeName = txtIngredientName.Text,
                Description = rbDescription.Text,
                //Image = picIngredient.Image != null ? ImageToByteArray(picIngredient.Image) : null
            };

            ingreTypeService.AddIngreType(type);
            MessageBox.Show("Thêm loại nguyên liệu thành công!");

            LoadIngredientTypesToUI();
            ClearInputFields1();
        }

        //private void btnUpload_Click(object sender, EventArgs e)
        //{
        //    OpenFileDialog ofd = new OpenFileDialog();
        //    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
        //    ofd.Title = "Chọn hình ảnh nguyên liệu";

        //    if (ofd.ShowDialog() == DialogResult.OK)
        //    {
        //        try
        //        {
        //            picIngredient.Image = Image.FromFile(ofd.FileName);
        //            picIngredient.SizeMode = PictureBoxSizeMode.StretchImage;
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("Không thể mở hình ảnh: " + ex.Message);
        //        }
        //    }
        //}

        private void btnAddIngre_Click(object sender, EventArgs e)
        {
            if (cbIngredientType.SelectedItem is IngredientType type)
            {
                Ingredient ing = new Ingredient
                {
                    IngredientName = txtIngredientName1.Text,
                    Price = decimal.Parse(txtPrice.Text),
                    UnitInStock = int.Parse(rbUnitInStock.Text),
                    IngredientTypeID = type.IngredientTypeID,
                    //Picture = picIngredient.Image != null ? ImageToByteArray(picIngredient.Image) : null
                };

                ingreService.AddIngre(ing);
                MessageBox.Show("Thêm nguyên liệu thành công!");
                LoadListView(type.IngredientTypeID);
            }
            ClearInputFields();

        }

        private void btnDeleteIngre_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn nguyên liệu để xóa.");
                return;
            }

            int ingreID = int.Parse(listView1.SelectedItems[0].Tag.ToString());

            ingreService.DeleteIngre(ingreID);
            MessageBox.Show("Xóa nguyên liệu thành công!");

            LoadListView((int)cbIngredientType.SelectedValue);
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUpdateIngre_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn nguyên liệu để cập nhật.");
                return;
            }

            int ingreID = int.Parse(listView1.SelectedItems[0].Tag.ToString());

            Ingredient ing = new Ingredient
            {
                IngredientID = ingreID,
                IngredientName = txtIngredientName1.Text,
                Price = decimal.Parse(txtPrice.Text),
                UnitInStock = int.Parse(rbUnitInStock.Text),
                IngredientTypeID = (int)cbIngredientType.SelectedValue,
                //Picture = picIngredient.Image != null ? ImageToByteArray(picIngredient.Image) : null
            };

            ingreService.UpdateIngre(ing);
            MessageBox.Show("Cập nhật nguyên liệu thành công!");

            LoadListView((int)cbIngredientType.SelectedValue);
        }
        

        private void cbIngredientType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbIngredientType.SelectedItem is IngredientType type)
            {
                LoadListView(type.IngredientTypeID);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = treeView1.SelectedNode;
            if (node != null)
            {
                int ingredientTypeID = (int)node.Tag;

                // Chọn item tương ứng trong combobox (nếu đã được bind)
                if (cbIngredientType.DataSource != null)
                {
                    try
                    {
                        cbIngredientType.SelectedValue = ingredientTypeID;
                    }
                    catch
                    {
                        // fallback: tìm theo text nếu SelectedValue không khả dụng
                        int idx = cbIngredientType.FindStringExact(node.Text);
                        if (idx >= 0) cbIngredientType.SelectedIndex = idx;
                    }
                }
                LoadListView(ingredientTypeID);
            }
        }

        private void ClearInputFields()
        {
            txtIngredientName1.Clear();
            txtPrice.Clear();
            rbUnitInStock.Clear();
            //picIngredient.Image = null;
        }

        private void ClearInputFields1()
        {
            txtIngredientName.Clear();
            rbDescription.Clear();
            //picIngredient.Image = null;
        }
    }
}

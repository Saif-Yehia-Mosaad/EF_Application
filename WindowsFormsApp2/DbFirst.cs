using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using WindowsFormsApp2.DbFirstModels;

namespace WindowsFormsApp2
{
    public partial class DbFirst : Form
    {
        DbFirstContext db = new DbFirstContext();
        int selectedId = 0;

        public DbFirst()
        {
            InitializeComponent();
        }

        private void DbFirst_Load(object sender, EventArgs e)
        {
            SeedCategories();
            LoadCategories();
            LoadProducts();

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }
        void SeedCategories()
        {
            if (!db.Categories.Any())
            {
                db.Categories.Add(new Categories { Name = "Electronics" });
                db.Categories.Add(new Categories { Name = "Clothes" });
                db.Categories.Add(new Categories { Name = "Food" });
                db.Categories.Add(new Categories { Name = "Accessories" });

                db.SaveChanges();
            }
        }
        void LoadCategories()
        {
            comboBox1.DataSource = db.Categories.ToList();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Id";
            comboBox1.SelectedIndex = -1;
        }

        void LoadProducts()
        {
            dataGridView1.DataSource = db.Products
                .Include(p => p.Category)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Quantity,
                    p.Price,
                    Category = p.Category.Name
                })
                .ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Products p = new Products()
            {
                Name = textBox1.Text,
                Quantity = int.Parse(textBox5.Text),
                Price = decimal.Parse(textBox4.Text),
                CategoryId = (int)comboBox1.SelectedValue
            };

            db.Products.Add(p);
            db.SaveChanges();

            LoadProducts();
            ClearFields();

            MessageBox.Show("Product Added Successfully");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            var product = db.Products.Find(selectedId);

            if (product != null)
            {
                product.Name = textBox1.Text;
                product.Quantity = int.Parse(textBox5.Text);
                product.Price = decimal.Parse(textBox4.Text);
                product.CategoryId = (int)comboBox1.SelectedValue;

                db.SaveChanges();
                LoadProducts();
                ClearFields();

                MessageBox.Show("Product Updated Successfully");
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            var product = db.Products.Find(selectedId);

            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();

                LoadProducts();
                ClearFields();

                MessageBox.Show("Deleted Successfully");
            }
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null &&
                dataGridView1.CurrentRow.Cells["Id"].Value != null)
            {
                selectedId = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["Id"].Value
                );

                var product = db.Products.Find(selectedId);

                if (product != null)
                {
                    textBox1.Text = product.Name;
                    textBox5.Text = product.Quantity.ToString();
                    textBox4.Text = product.Price.ToString();
                    comboBox1.SelectedValue = product.CategoryId;
                }
            }
        }
        void ClearFields()
        {
            textBox1.Clear();
            textBox5.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
            selectedId = 0;
        }
    }
}
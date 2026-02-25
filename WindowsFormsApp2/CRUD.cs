using System;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp2.Models;

namespace WindowsFormsApp2
{
    public partial class CRUD : Form
    {
        TaskDbContext db = new TaskDbContext();
        int selectedId = 0;

        public CRUD()
        {
            InitializeComponent();
        }

        private void CRUD_Load(object sender, EventArgs e)
        {
            SeedCategories();
            LoadCategories();
            LoadProducts();

            // إعدادات مهمة للجريد
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        // =========================
        // Seed Categories
        // =========================
        void SeedCategories()
        {
            if (!db.Categories.Any())
            {
                db.Categories.Add(new Category { Name = "Electronics" });
                db.Categories.Add(new Category { Name = "Clothes" });
                db.Categories.Add(new Category { Name = "Food" });
                db.Categories.Add(new Category { Name = "Accessories" });

                db.SaveChanges();
            }
        }

        // =========================
        // Load Categories
        // =========================
        void LoadCategories()
        {
            comboBox1.DataSource = db.Categories.ToList();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Id";
            comboBox1.SelectedIndex = -1;
        }

        // =========================
        // Load Products
        // =========================
        void LoadProducts()
        {
            dataGridView1.DataSource = db.Products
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

        // =========================
        // ADD
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            Product p = new Product()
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

        // =========================
        // UPDATE
        // =========================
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

        // =========================
        // DELETE
        // =========================
        // =========================
        // DELETE
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a product first");
                return;
            }

            int id = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["Id"].Value
            );

            var product = db.Products.Find(id);

            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
                LoadProducts();
                ClearFields();

                MessageBox.Show("Deleted Successfully");
            }
        }

        // =========================
        // SelectionChanged (المهم)
        // =========================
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

        // =========================
        // Clear Fields
        // =========================
        void ClearFields()
        {
            textBox1.Clear();
            textBox5.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
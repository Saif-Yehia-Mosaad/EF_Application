namespace WindowsFormsApp2
{
    partial class DbFirst
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // comboBox1
            this.comboBox1.Location = new System.Drawing.Point(547, 61);
            this.comboBox1.Size = new System.Drawing.Size(121, 24);

            // textBox1
            this.textBox1.Location = new System.Drawing.Point(154, 58);
            this.textBox1.Size = new System.Drawing.Size(147, 22);

            // textBox5
            this.textBox5.Location = new System.Drawing.Point(154, 93);
            this.textBox5.Size = new System.Drawing.Size(147, 22);

            // textBox4
            this.textBox4.Location = new System.Drawing.Point(154, 125);
            this.textBox4.Size = new System.Drawing.Size(147, 22);

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(12, 275);
            this.dataGridView1.Size = new System.Drawing.Size(776, 159);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;

            // button1 (Add)
            this.button1.Location = new System.Drawing.Point(352, 178);
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.Text = "Add";

            // button2 (Update)
            this.button2.Location = new System.Drawing.Point(352, 207);
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.Text = "Update";

            // button3 (Delete)
            this.button3.Location = new System.Drawing.Point(352, 236);
            this.button3.Size = new System.Drawing.Size(75, 28);
            this.button3.Text = "Delete";

            // =========================
            // 🔥 ربط الأحداث هنا
            // =========================
            this.Load += new System.EventHandler(this.DbFirst_Load);

            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button3.Click += new System.EventHandler(this.button3_Click);

            this.dataGridView1.SelectionChanged +=
                new System.EventHandler(this.dataGridView1_SelectionChanged);

            // =========================

            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);

            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "DbFirst";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
    }
}
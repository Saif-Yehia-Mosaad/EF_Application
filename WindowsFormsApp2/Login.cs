#region DbFirst
//using System;
//using System.Linq;
//using System.Windows.Forms;
//using WindowsFormsApp2.DbFirstModels;

//namespace WindowsFormsApp2
//{
//    public partial class Login : Form
//    {
//        public Login()
//        {
//            InitializeComponent();
//            textBox2.UseSystemPasswordChar = true;
//            this.AcceptButton = btnLogin;
//        }

//        private void btnLogin_Click(object sender, EventArgs e)
//        {
//            string email = textBox1.Text.Trim();
//            string password = textBox2.Text.Trim();

//            using (var context = new DbFirstContext())
//            {
//                var user = context.Users
//                    .FirstOrDefault(u => u.Email == email && u.Password == password);

//                if (user != null)
//                {
//                    MessageBox.Show("Login Successful");

//                    DbFirst form = new DbFirst();
//                    form.Show();
//                    this.Hide();
//                }
//                else
//                {
//                    MessageBox.Show("Invalid Email or Password");
//                }
//            }
//        }
//    }
//}
#endregion
#region CodeFirst
using System;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp2.DbFirstModels;

namespace WindowsFormsApp2
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            using (var context = new TaskDbContext())
            {
                var user = context.Users
                    .FirstOrDefault(u => u.Email == email && u.Password == password);

                if (user != null)
                {
                    MessageBox.Show("Login Successful");

                    CRUD form = new CRUD();
                    form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Email or Password");
                }
            }
        }
    }
}
#endregion
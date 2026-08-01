using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    public partial class LoginForm : Form
    {
        public Users LoggedInUser;
        public LoginForm()
        {
            InitializeComponent();
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string username = UsernameText.Text;
            string password = PasswordText.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("ایمیل و رمز عبور را وارد کنید.");
                return;
            }
                AppDbContext db = new AppDbContext();
                Users user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user == null)
                {
                    MessageBox.Show("ایمیل یا رمز عبور اشتباه است.");
                    return;
                }
            
                LoggedInUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

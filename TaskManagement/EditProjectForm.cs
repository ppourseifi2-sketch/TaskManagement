using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    public partial class EditProjectForm : Form
    {
        private int projectId;
        public EditProjectForm(int projectId)
        {
            InitializeComponent();
            this.projectId = projectId;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);
        }

        private void EditProjectForm_Load(object sender, EventArgs e)
        {
            AppDbContext db = new AppDbContext();

            foreach (Projects p in db.Projects)
            {
                if (p.Id == projectId)
                {
                    txtTitle.Text = p.Title;
                    txtDescription.Text = p.Description;
                }
            }
        }
        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("عنوان پروژه را وارد کنید.");
                return;
            }

            AppDbContext db = new AppDbContext();

            foreach (Projects p in db.Projects)
            {
                if (p.Id == projectId)
                {
                    p.Title = txtTitle.Text;
                    p.Description = txtDescription.Text;
                }
            }

            db.SaveChanges();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
    


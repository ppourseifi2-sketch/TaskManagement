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
    public partial class CreateProjectForm : Form
    {
       
 private Users currentUser;
       

        public CreateProjectForm(Users currentUser)
        {
            InitializeComponent();
           
           
           this.currentUser = currentUser;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);

        }

        private void CreateProjectForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("عنوان پروژه را وارد کنید.");
                return;
            }

            AppDbContext db = new AppDbContext();

            Projects newProject = new Projects();
            newProject.Title = txtTitle.Text;
            newProject.Description = txtDescription.Text;
            newProject.OwnerId = currentUser.Id;
            newProject.CreatedAt = DateTime.Now;

            db.Projects.Add(newProject);
            db.SaveChanges();

            ProjectMember ownerMembership = new ProjectMember();
            ownerMembership.ProjectId = newProject.Id;
            ownerMembership.UserId = currentUser.Id;
            ownerMembership.Role = "Owner";

            db.ProjectMembers.Add(ownerMembership);
            db.SaveChanges();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
    


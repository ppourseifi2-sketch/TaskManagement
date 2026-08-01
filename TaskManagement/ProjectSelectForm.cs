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
    public partial class ProjectSelectForm : Form
    {
        public Users CurrentUser;
        public Projects SelectedProject;
        public string SelectedRole;

        private List<Projects> myProjectsList;

        public ProjectSelectForm(Users user)
        {

            InitializeComponent();
            CurrentUser = user;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);
        }
        private void ProjectSelectForm_Load(object sender, EventArgs e)
        {

            AppDbContext db = new AppDbContext();

            myProjectsList = new List<Projects>();

            foreach (ProjectMember member in db.ProjectMembers.ToList())
            {
                if (member.UserId == CurrentUser.Id)
                {
                    Projects p = db.Projects.Find(member.ProjectId);

                    if (p != null)
                    {
                        myProjectsList.Add(p);
                    }
                }
            }

            dgvProjects.DataSource = null;
            dgvProjects.AutoGenerateColumns = true;
            dgvProjects.DataSource = myProjectsList;
        }
        

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک پروژه انتخاب کنید.");
                return;
            }

            Projects selected = (Projects)dgvProjects.SelectedRows[0].DataBoundItem;

            AppDbContext db = new AppDbContext();
            string foundRole = "";

            foreach (ProjectMember member in db.ProjectMembers)
            {
                if (member.ProjectId == selected.Id && member.UserId == CurrentUser.Id)
                {
                    foundRole = member.Role;
                }
            }

            SelectedProject = selected;
            SelectedRole = foundRole;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void dgvProjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNewProject_Click(object sender, EventArgs e)
        {

            CreateProjectForm form = new CreateProjectForm(CurrentUser);
            DialogResult result = form.ShowDialog();

            if (result == DialogResult.OK)
            {
                ProjectSelectForm_Load(sender, e);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

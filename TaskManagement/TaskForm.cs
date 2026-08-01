using ExitHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    public partial class TaskForm : Form
    {
        private int projectId;
        private int? taskId;
        private List<Users> projectUsers;

        public TaskForm(int projectId, int? taskId)
        {
            InitializeComponent();
            this.projectId = projectId;
            this.taskId = taskId;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);
        }

        private void TaskForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Add("To Do");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Done");

            LoadProjectUsers();

            if (taskId != null)
            {
                this.Text = "ویرایش تسک";

                AppDbContext db = new AppDbContext();

                foreach (ProjectTask t in db.Tasks)
                {
                    if (t.Id == taskId)
                    {
                        txtTitle.Text = t.Title;
                        txtDescription.Text = t.Description;
                        cmbStatus.Text = t.Status;

                        if (t.AssignedUserId != null)
                        {
                            SelectUserInCombo((int)t.AssignedUserId);
                        }
                    }
                }
            }
            else
            {
                this.Text = "افزودن تسک";
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void LoadProjectUsers()
        {
            AppDbContext db = new AppDbContext();
            projectUsers = new List<Users>();

            foreach (ProjectMember member in db.ProjectMembers)
            {
                if (member.ProjectId == projectId)
                {
                    foreach (Users u in db.Users)
                    {
                        if (u.Id == member.UserId)
                        {
                            projectUsers.Add(u);
                        }
                    }
                }
            }

            cmbAssignedUser.Items.Add("(بدون تخصیص)");

            foreach (Users u in projectUsers)
            {
                cmbAssignedUser.Items.Add(u.Name);
            }

            cmbAssignedUser.SelectedIndex = 0;
        }

        private void SelectUserInCombo(int userId)
        {
            foreach (Users u in projectUsers)
            {
                if (u.Id == userId)
                {
                    cmbAssignedUser.Text = u.Name;
                }
            }
        }

        private int? GetSelectedUserId()
        {
            if (cmbAssignedUser.Text == "(بدون تخصیص)" || cmbAssignedUser.Text == "")
            {
                return null;
            }

            foreach (Users u in projectUsers)
            {
                if (u.Name == cmbAssignedUser.Text)
                {
                    return u.Id;
                }
            }

            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "")
            {
                MessageBox.Show("عنوان تسک را وارد کنید.");
                return;
            }

            AppDbContext db = new AppDbContext();
            int? assignedId = GetSelectedUserId();

            if (taskId == null)
            {
                ProjectTask newTask = new ProjectTask();
                newTask.Title = txtTitle.Text;
                newTask.Description = txtDescription.Text;
                newTask.Status = cmbStatus.Text;
                newTask.ProjectId = projectId;
                newTask.AssignedUserId = assignedId;

                db.Tasks.Add(newTask);
            }
            else
            {
                foreach (ProjectTask t in db.Tasks)
                {
                    if (t.Id == taskId)
                    {
                        t.Title = txtTitle.Text;
                        t.Description = txtDescription.Text;
                        t.Status = cmbStatus.Text;
                        t.AssignedUserId = assignedId;
                    }
                }
            }

            db.SaveChanges();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppExit.ExitProgram();
        }
    }
}

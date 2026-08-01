using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    public partial class MainForm : Form
    {
        public Users CurrentUser;
        public Projects CurrentProject;
        public string CurrentRole;

        public MainForm(Users user, Projects project, string role)
        {
            InitializeComponent();
            CurrentUser = user;
            CurrentProject = project;
            CurrentRole = role;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);

            Welcomelbl.Text = "خوش آمدید " + CurrentUser.Name + " | پروژه: " + CurrentProject.Title + " | نقش: " + CurrentRole;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadTasks();
            SetPermissions();
            LoadFilterOptions();

        }

        private void LoadTasks()
        {
            AppDbContext db = new AppDbContext();
            List<ProjectTask> taskList = new List<ProjectTask>();

            foreach (ProjectTask t in db.Tasks)
            {
                if (t.ProjectId == CurrentProject.Id)
                {
                    taskList.Add(t);
                }
            }
            dgvTasks.DataSource = null;
            dgvTasks.DataSource = taskList;
        }
        private void SetPermissions()
        {
            if (CurrentRole == "member")
            {
                btnAddTask.Enabled = false;
                btnEditTask.Enabled = false;
                btnDeleteTask.Enabled = false;
                btnManageMembers.Enabled = false;
                btnEditProject.Enabled = false;
            }
            else if (CurrentRole == "Admin")
            {
                btnAddTask.Enabled = true;
                btnEditTask.Enabled = true;
                btnDeleteTask.Enabled = true;
                 btnManageMembers.Enabled = false;
                btnEditProject.Enabled = false;
            }
            else if (CurrentRole == "Owner")
            {
                btnAddTask.Enabled = true;
                btnEditTask.Enabled = true;
                btnDeleteTask.Enabled = true;
                btnManageMembers.Enabled = true;
                btnEditProject.Enabled = true;
            }
        }
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            MessageBox.Show("افزودن تسک - در حال ساخت");
            TaskForm taskForm = new TaskForm(CurrentProject.Id, null);
            DialogResult result = taskForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadTasks();
            }
        }

        private void btnEditTask_Click(object sender, EventArgs e)
        {

            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک تسک انتخاب کنید.");
                return;
            }
            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک تسک انتخاب کنید.");
                return;
            }

            ProjectTask selected = (ProjectTask)dgvTasks.SelectedRows[0].DataBoundItem;

            TaskForm taskForm = new TaskForm(CurrentProject.Id, selected.Id);
            DialogResult result = taskForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                LoadTasks();
            }
            MessageBox.Show("ویرایش تسک . در حال ساخت");
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {

            if (dgvTasks.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک تسک انتخاب کنید");
                return;
            }
            ProjectTask selected = (ProjectTask)dgvTasks.SelectedRows[0].DataBoundItem;

            DialogResult confirm = MessageBox.Show("مطمئنی می‌خوای حذفش کنی؟", "تایید حذف", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                AppDbContext db = new AppDbContext();
                ProjectTask taskToDelete = null;

                foreach (ProjectTask t in db.Tasks)
                {
                    if (t.Id == selected.Id)
                    {
                        taskToDelete = t;
                    }
                }

                if (taskToDelete != null)
                {
                    db.Tasks.Remove(taskToDelete);
                    db.SaveChanges();
                    LoadTasks();
                }
            }
        }

        private void btnManageMembers_Click(object sender, EventArgs e)
        {
            
            ManageMembersForm form = new ManageMembersForm(CurrentProject.Id);
            form.ShowDialog();
        }

        private void LoadFilterOptions()
        {
            cmbFilterStatus.Items.Add("همه");
            cmbFilterStatus.Items.Add("To Do");
            cmbFilterStatus.Items.Add("In Progress");
            cmbFilterStatus.Items.Add("Done");
            cmbFilterStatus.SelectedIndex = 0;
        }
        private void FilterTasks()
        {
            AppDbContext db = new AppDbContext();
            List<ProjectTask> taskList = new List<ProjectTask>();
            string selectedStatus = cmbFilterStatus.Text;

            foreach (ProjectTask t in db.Tasks)
            {
                if (t.ProjectId == CurrentProject.Id)
                {
                    if (selectedStatus == "همه" || t.Status == selectedStatus)
                    {
                        taskList.Add(t);
                    }
                }
            }

            dgvTasks.DataSource = null;
            dgvTasks.DataSource = taskList;
        }
            
        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterTasks();
        }

        private void btnEditProject_Click(object sender, EventArgs e)
        {
           
        
            EditProjectForm form = new EditProjectForm(CurrentProject.Id);
            form.ShowDialog();
        
    }

        private void btnBack_Click(object sender, EventArgs e)
        {

            this.Hide();

            ProjectSelectForm projectForm = new ProjectSelectForm(CurrentUser);
            DialogResult result = projectForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                MainForm newMainForm = new MainForm(CurrentUser, projectForm.SelectedProject, projectForm.SelectedRole);
                newMainForm.FormClosed += (s, e2) => { this.Close(); };
                newMainForm.Show();
            }
            else
            {
                Application.Exit();
            }
        }
    }

    }


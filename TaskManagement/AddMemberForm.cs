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
    public partial class AddMemberForm : Form
    {
        private int projectId;
        private List<Users> availableUsers;



        private void AddMemberForm_Load(object sender, EventArgs e)
        {

            cmbRole.Items.Add("Member");
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Owner");
            cmbRole.SelectedIndex = 0;

            LoadAvailableUsers();
        }

        private void LoadAvailableUsers()
        {
            AppDbContext db = new AppDbContext();
            availableUsers = new List<Users>();

            List<int> existingMemberIds = new List<int>();

            foreach (ProjectMember pm in db.ProjectMembers)
            {
                if (pm.ProjectId == projectId)
                {
                    existingMemberIds.Add(pm.UserId);
                }
            }

            foreach (Users u in db.Users)
            {
                if (!existingMemberIds.Contains(u.Id))
                {
                    availableUsers.Add(u);
                    cmbUsers.Items.Add(u.Name);
                }
            }

            if (cmbUsers.Items.Count > 0)
            {
                cmbUsers.SelectedIndex = 0;
            }
        }
        public AddMemberForm(int projectId)
        {
            InitializeComponent();
            this.projectId = projectId;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);
        }
        public AddMemberForm()
        {
            InitializeComponent();
        }

        private void cmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedItem == null)
            {
                MessageBox.Show("کاربری برای افزودن وجود ندارد یا انتخاب نشده.");
                return;
            }

            string selectedName = cmbUsers.Text;
            Users selectedUser = null;

            foreach (Users u in availableUsers)
            {
                if (u.Name == selectedName)
                {
                    selectedUser = u;
                }
            }

            if (selectedUser == null)
            {
                MessageBox.Show("کاربر پیدا نشد.");
                return;
            }

            AppDbContext db = new AppDbContext();

            ProjectMember newMember = new ProjectMember();
            newMember.ProjectId = projectId;
            newMember.UserId = selectedUser.Id;
            newMember.Role = cmbRole.Text;

            db.ProjectMembers.Add(newMember);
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

    


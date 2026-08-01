using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    public partial class ManageMembersForm : Form
    {
        private int projectId;
        private List<MemberDisplay> memberList;

        public ManageMembersForm(int projectId)
        {
            InitializeComponent();
            this.projectId = projectId;
            AppTheme.ApplyFormTheme(this);
            AppTheme.ApplyTheme(this);
            AppTheme.ApplyBackButton(btnBack);
        }

        private void ManageMembersForm_Load(object sender, EventArgs e)
        {
            cmbNewRole.Items.Add("Member");
            cmbNewRole.Items.Add("Admin");
            cmbNewRole.Items.Add("Owner");
            cmbNewRole.SelectedIndex = 0;

            LoadMembers();
        }

        private void LoadMembers()
        {
            AppDbContext db = new AppDbContext();
            memberList = new List<MemberDisplay>();

            foreach (ProjectMember pm in db.ProjectMembers)
            {
                if (pm.ProjectId == projectId)
                {
                    foreach (Users u in db.Users)
                    {
                        if (u.Id == pm.UserId)
                        {
                            MemberDisplay md = new MemberDisplay();
                            md.MemberId = pm.Id;
                            md.UserName = u.Name;
                            md.Role = pm.Role;
                            memberList.Add(md);
                        }
                    }
                }
            }

            dgvMembers.DataSource = null;
            dgvMembers.DataSource = memberList;
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک عضو انتخاب کنید.");
                return;
            }

            MemberDisplay selected = (MemberDisplay)dgvMembers.SelectedRows[0].DataBoundItem;

            AppDbContext db = new AppDbContext();

            foreach (ProjectMember pm in db.ProjectMembers)
            {
                if (pm.Id == selected.MemberId)
                {
                    pm.Role = cmbNewRole.Text;
                }
            }

            db.SaveChanges();
            LoadMembers();

            MessageBox.Show("نقش با موفقیت تغییر کرد.");
        }

        private void btnRemoveMember_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک عضو انتخاب کنید.");
                return;
            }

            MemberDisplay selected = (MemberDisplay)dgvMembers.SelectedRows[0].DataBoundItem;

            DialogResult confirm = MessageBox.Show("مطمئنی می‌خوای این عضو رو حذف کنی؟", "تایید حذف", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                AppDbContext db = new AppDbContext();
                ProjectMember memberToRemove = null;

                foreach (ProjectMember pm in db.ProjectMembers)
                {
                    if (pm.Id == selected.MemberId)
                    {
                        memberToRemove = pm;
                    }
                }

                if (memberToRemove != null)
                {
                    db.ProjectMembers.Remove(memberToRemove);
                    db.SaveChanges();
                    LoadMembers();
                }
            }
        }

        private void btnChangeRole_Click_1(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک عضو انتخاب کنید.");
                return;
            }

            MemberDisplay selected = (MemberDisplay)dgvMembers.SelectedRows[0].DataBoundItem;

            AppDbContext db = new AppDbContext();

            foreach (ProjectMember pm in db.ProjectMembers)
            {
                if (pm.Id == selected.MemberId)
                {
                    pm.Role = cmbNewRole.Text;
                }
            }

            db.SaveChanges();
            LoadMembers();

            MessageBox.Show("نقش با موفقیت تغییر کرد.");
        }

        private void btnRemoveMember_Click_1(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک عضو انتخاب کنید.");
                return;
            }

            MemberDisplay selected = (MemberDisplay)dgvMembers.SelectedRows[0].DataBoundItem;

            DialogResult confirm = MessageBox.Show("مطمئنی می‌خوای این عضو رو حذف کنی؟", "تایید حذف", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                AppDbContext db = new AppDbContext();
                ProjectMember memberToRemove = null;

                foreach (ProjectMember pm in db.ProjectMembers)
                {
                    if (pm.Id == selected.MemberId)
                    {
                        memberToRemove = pm;
                    }
                }

                if (memberToRemove != null)
                {
                    db.ProjectMembers.Remove(memberToRemove);
                    db.SaveChanges();
                    LoadMembers();
                }
            }
        }

        public class MemberDisplay
        {
            public int MemberId { get; set; }
            public string UserName { get; set; }
            public string Role { get; set; }
        }

        private void cmbNewRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            AddMemberForm Form = new AddMemberForm(projectId);
            DialogResult result = Form.ShowDialog();


            if (result == DialogResult.OK)
            {
                LoadMembers();

            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
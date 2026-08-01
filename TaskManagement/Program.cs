using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagement.Data;

namespace TaskManagement
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool keepRunning = true;

            while (keepRunning)
            {
                LoginForm loginForm = new LoginForm();
                DialogResult loginResult = loginForm.ShowDialog();

                if (loginResult == DialogResult.OK)
                {
                    ProjectSelectForm projectForm = new ProjectSelectForm(loginForm.LoggedInUser);
                    DialogResult projectResult = projectForm.ShowDialog();

                    if (projectResult == DialogResult.OK)
                    {
                        MainForm mainForm = new MainForm(loginForm.LoggedInUser, projectForm.SelectedProject, projectForm.SelectedRole);
                        Application.Run(mainForm);
                        keepRunning = false;
                    }
                }
                else
                {
                    keepRunning = false;
                }
            }
        }
    }
}

#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using AB.UI.GHF;

namespace AB.Settings.Manager
{
    public partial class FormMain : ABUIGHFFormMain
    {
        public FormMain()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            InitializeUserLoginToolStripStatusLabel(toolStripStatusLabel_userlogin);
        }

        private void minimizeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MinimizeAllForms(this);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllForms(this);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication(this);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayAbout();
        }
        
        private void applicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormApplications));
        }

        private void modulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormModules));
        }

        private void settingsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormSettings));
        }
    }
}

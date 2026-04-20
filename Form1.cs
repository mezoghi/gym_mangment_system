using System;
using System.Windows.Forms;

namespace gym_mangment_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyVisualStyles();
        }

        private void ApplyVisualStyles()
        {
            UiTheme.ApplyFormStyle(this);
            UiTheme.StyleCard(mainPanel, 36);
            UiTheme.StyleCard(pnlHeroStats, 20, true);
            UiTheme.StyleTextBox(txtUser);
            UiTheme.StyleTextBox(txtPass);
            UiTheme.StylePrimaryButton(btnLogin);
            UiTheme.StyleSecondaryButton(btnExit);
            lnkForgot.LinkColor = UiTheme.Accent;
            lnkForgot.ActiveLinkColor = UiTheme.Accent;
            lnkForgot.VisitedLinkColor = UiTheme.Accent;
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            Hide();
            dashboard.ShowDialog(this);
            Close();
        }
    }
}

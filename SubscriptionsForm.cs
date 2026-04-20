using System;
using System.Data;
using System.Windows.Forms;

namespace gym_mangment_system
{
    public partial class SubscriptionsForm : Form
    {
        private readonly DataTable subscriptionsTable = new DataTable();

        public SubscriptionsForm()
        {
            InitializeComponent();
            ApplyVisualStyles();
            ConfigureGrid();
            LoadSampleData();
            BindEvents();
        }

        private void ApplyVisualStyles()
        {
            UiTheme.ApplyFormStyle(this);
            UiTheme.StyleCard(headerPanel, 24);
            UiTheme.StyleCard(toolbarPanel, 20);
            UiTheme.StyleCard(gridPanel, 20);
            UiTheme.StyleTextBox(txtSearch);
            UiTheme.StyleComboBox(cmbPlanFilter);
            UiTheme.StyleSecondaryButton(btnAddMonth);
            UiTheme.StyleSecondaryButton(btnAddYear);
            UiTheme.StylePrimaryButton(btnAddVIP);
            UiTheme.StyleDataGrid(gridSubs);

            lblCount.BackColor = UiTheme.AccentSoft;
            lblCount.ForeColor = UiTheme.Accent;
            lblCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        }

        private void ConfigureGrid()
        {
            subscriptionsTable.Columns.Add("Code");
            subscriptionsTable.Columns.Add("MemberName");
            subscriptionsTable.Columns.Add("PlanType");
            subscriptionsTable.Columns.Add("StartDate");
            subscriptionsTable.Columns.Add("EndDate");
            subscriptionsTable.Columns.Add("Status");
            subscriptionsTable.Columns.Add("Remaining");

            gridSubs.DataSource = subscriptionsTable;
            gridSubs.Columns["Code"].HeaderText = "رقم العضوية";
            gridSubs.Columns["MemberName"].HeaderText = "الاسم";
            gridSubs.Columns["PlanType"].HeaderText = "الباقة";
            gridSubs.Columns["StartDate"].HeaderText = "البداية";
            gridSubs.Columns["EndDate"].HeaderText = "الانتهاء";
            gridSubs.Columns["Status"].HeaderText = "الحالة";
            gridSubs.Columns["Remaining"].HeaderText = "المتبقي";

            cmbPlanFilter.Items.AddRange(new object[]
            {
                "كل الباقات",
                "شهري",
                "سنوي",
                "VIP"
            });
            cmbPlanFilter.SelectedIndex = 0;
        }

        private void LoadSampleData()
        {
            subscriptionsTable.Rows.Add("GM-1001", "أحمد محمد", "شهري", "2026/04/01", "2026/04/30", "نشط", "10 أيام");
            subscriptionsTable.Rows.Add("GM-1002", "سارة علي", "سنوي", "2026/01/10", "2027/01/09", "نشط", "264 يوم");
            subscriptionsTable.Rows.Add("GM-1003", "خالد إبراهيم", "VIP", "2026/03/18", "2026/05/17", "معلق", "27 يوم");
            subscriptionsTable.Rows.Add("GM-1004", "ليلى عمر", "شهري", "2026/04/07", "2026/05/06", "نشط", "16 يوم");
            subscriptionsTable.Rows.Add("GM-1005", "محمد سالم", "سنوي", "2025/11/25", "2026/11/24", "نشط", "218 يوم");
            subscriptionsTable.Rows.Add("GM-1006", "هند فؤاد", "VIP", "2026/02/15", "2026/05/15", "قرب الانتهاء", "25 يوم");
            UpdateSummary();
        }

        private void BindEvents()
        {
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbPlanFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            btnAddMonth.Click += (s, e) => ShowAction("تم فتح نموذج الاشتراك الشهري.");
            btnAddYear.Click += (s, e) => ShowAction("تم فتح نموذج الاشتراك السنوي.");
            btnAddVIP.Click += (s, e) => ShowAction("تم فتح نموذج اشتراك VIP.");
        }

        private void ApplyFilters()
        {
            string search = EscapeFilterValue(txtSearch.Text.Trim());
            string selectedPlan = cmbPlanFilter.SelectedItem == null ? "كل الباقات" : cmbPlanFilter.SelectedItem.ToString();

            string filter = string.Empty;
            if (!string.IsNullOrWhiteSpace(search))
            {
                filter = string.Format("Code LIKE '%{0}%' OR MemberName LIKE '%{0}%'", search);
            }

            if (selectedPlan != "كل الباقات")
            {
                string planFilter = string.Format("PlanType = '{0}'", EscapeFilterValue(selectedPlan));
                filter = string.IsNullOrEmpty(filter) ? planFilter : filter + " AND " + planFilter;
            }

            subscriptionsTable.DefaultView.RowFilter = filter;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            int visibleCount = subscriptionsTable.DefaultView.Count;
            lblCount.Text = string.Format("المعروض حالياً: {0} مشترك", visibleCount);
        }

        private static string EscapeFilterValue(string value)
        {
            return value.Replace("'", "''");
        }

        private void ShowAction(string message)
        {
            MessageBox.Show(message, "إدارة الاشتراكات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace gym_mangment_system
{
    public partial class DashboardForm : Form
    {
        private readonly Timer clockTimer = new Timer();

        public DashboardForm()
        {
            InitializeComponent();
            ApplyVisualStyles();
            AssignNavEvents();
            StartClock();
        }

        private void ApplyVisualStyles()
        {
            UiTheme.ApplyFormStyle(this);
            UiTheme.StyleCard(headerPanel, 28);
            UiTheme.StyleCard(pnlStat1, 20);
            UiTheme.StyleCard(pnlStat2, 20);
            UiTheme.StyleCard(pnlStat3, 20);
            UiTheme.StyleCard(pnlStat4, 20);
            UiTheme.StyleCard(chartPanel, 24);
            UiTheme.StyleCard(alertsPanel, 24);
            UiTheme.StyleCard(storePanel, 24);

            UiTheme.StyleNavButton(btnNavHome, true);
            UiTheme.StyleNavButton(btnNavSubs);
            UiTheme.StyleNavButton(btnNavStore);
            UiTheme.StyleNavButton(btnNavDiet);
            UiTheme.StyleNavButton(btnNavReports);

            UiTheme.StylePrimaryButton(btnQuickAdd);
            UiTheme.StyleSecondaryButton(btnInvoice);
            UiTheme.StyleSecondaryButton(btnStore1);
            UiTheme.StyleSecondaryButton(btnStore2);
            UiTheme.StyleSecondaryButton(btnStore3);
            UiTheme.StyleSecondaryButton(btnStore4);
            UiTheme.StyleSecondaryButton(btnStore5);
            UiTheme.StyleSecondaryButton(btnStore6);

            UiTheme.StyleListBox(listAlerts);
            UiTheme.StyleMetricValue(lblStatVal1, UiTheme.Warning);
            UiTheme.StyleMetricValue(lblStatVal2, UiTheme.Accent);
            UiTheme.StyleMetricValue(lblStatVal3, UiTheme.Success);
            UiTheme.StyleMetricValue(lblStatVal4, UiTheme.TextPrimary);

            lblDateChip.BackColor = UiTheme.AccentSoft;
            lblDateChip.ForeColor = UiTheme.Accent;
            lblDateChip.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);

            lblStatusLeft.ForeColor = UiTheme.Success;
            lblStatusCenter.ForeColor = UiTheme.TextSecondary;
            lblStatusRight.ForeColor = UiTheme.TextPrimary;
            statusBar.Paint += StatusBar_Paint;
        }

        private void AssignNavEvents()
        {
            btnNavSubs.Click += (s, e) => OpenDialog(new SubscriptionsForm());
            btnNavStore.Click += (s, e) => OpenDialog(new StoreForm());
            btnNavDiet.Click += (s, e) => OpenDialog(new DietPlanForm());
            btnNavReports.Click += (s, e) => OpenDialog(new ReportsForm());
            btnQuickAdd.Click += (s, e) => OpenDialog(new SubscriptionsForm());
            btnStore1.Click += (s, e) => OpenDialog(new SubscriptionsForm());
            btnStore2.Click += (s, e) => OpenDialog(new SubscriptionsForm());
            btnStore3.Click += (s, e) => OpenDialog(new StoreForm());
            btnStore4.Click += (s, e) => OpenDialog(new DietPlanForm());
            btnStore5.Click += (s, e) => OpenDialog(new ReportsForm());
            btnStore6.Click += (s, e) => MessageBox.Show("تم تجهيز مركز الرسائل للعملاء في الواجهة الجديدة.", "رسائل العملاء", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnInvoice.Click += (s, e) => MessageBox.Show("يمكن الوصول إلى كل المهام الأساسية مباشرة من هذه اللوحة.", "الإجراءات السريعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void StartClock()
        {
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => UpdateClock();
            clockTimer.Start();
            UpdateClock();
            FormClosed += (s, e) => clockTimer.Dispose();
        }

        private void UpdateClock()
        {
            string nowText = DateTime.Now.ToString("yyyy/MM/dd  HH:mm");
            lblDateChip.Text = "آخر تحديث " + DateTime.Now.ToString("HH:mm");
            lblStatusCenter.Text = "الوقت الحالي: " + nowText;
        }

        private void OpenDialog(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
        }

        private void StatusBar_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(UiTheme.Border))
            {
                e.Graphics.DrawLine(pen, 0, 0, statusBar.Width, 0);
            }
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle chartBounds = new Rectangle(28, 102, chartPanel.ClientSize.Width - 56, chartPanel.ClientSize.Height - 142);
            if (chartBounds.Width <= 0 || chartBounds.Height <= 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int[] values = { 58, 72, 68, 89, 96, 112, 108 };
            string[] labels = { "ينا", "فبر", "مار", "أبر", "ماي", "يون", "يول" };
            int maxValue = 120;

            using (Pen gridPen = new Pen(UiTheme.Border))
            using (Pen axisPen = new Pen(Color.FromArgb(203, 213, 225)))
            using (Pen linePen = new Pen(UiTheme.Accent, 3F))
            using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(60, UiTheme.Accent)))
            using (SolidBrush dotBrush = new SolidBrush(UiTheme.Accent))
            using (SolidBrush textBrush = new SolidBrush(UiTheme.TextSecondary))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int y = chartBounds.Top + ((chartBounds.Height / 4) * i);
                    e.Graphics.DrawLine(gridPen, chartBounds.Left, y, chartBounds.Right, y);
                }

                e.Graphics.DrawLine(axisPen, chartBounds.Left, chartBounds.Bottom, chartBounds.Right, chartBounds.Bottom);

                PointF[] points = new PointF[values.Length];
                float stepX = values.Length > 1 ? (float)chartBounds.Width / (values.Length - 1) : chartBounds.Width;

                for (int i = 0; i < values.Length; i++)
                {
                    float x = chartBounds.Left + (stepX * i);
                    float y = chartBounds.Bottom - ((float)values[i] / maxValue * chartBounds.Height);
                    points[i] = new PointF(x, y);
                }

                using (GraphicsPath fillPath = new GraphicsPath())
                {
                    fillPath.AddLines(points);
                    fillPath.AddLine(points[points.Length - 1].X, points[points.Length - 1].Y, chartBounds.Right, chartBounds.Bottom);
                    fillPath.AddLine(chartBounds.Right, chartBounds.Bottom, chartBounds.Left, chartBounds.Bottom);
                    fillPath.CloseFigure();
                    e.Graphics.FillPath(fillBrush, fillPath);
                }

                e.Graphics.DrawLines(linePen, points);

                for (int i = 0; i < points.Length; i++)
                {
                    RectangleF dotRect = new RectangleF(points[i].X - 4, points[i].Y - 4, 8, 8);
                    e.Graphics.FillEllipse(dotBrush, dotRect);

                    string valueText = values[i].ToString();
                    Size valueSize = TextRenderer.MeasureText(valueText, new Font("Segoe UI", 9F, FontStyle.Bold));
                    Point valuePoint = new Point((int)points[i].X - (valueSize.Width / 2), (int)points[i].Y - 24);
                    TextRenderer.DrawText(e.Graphics, valueText, new Font("Segoe UI", 9F, FontStyle.Bold), valuePoint, UiTheme.TextPrimary);

                    Size labelSize = TextRenderer.MeasureText(labels[i], new Font("Segoe UI", 9F, FontStyle.Regular));
                    Point labelPoint = new Point((int)points[i].X - (labelSize.Width / 2), chartBounds.Bottom + 8);
                    TextRenderer.DrawText(e.Graphics, labels[i], new Font("Segoe UI", 9F, FontStyle.Regular), labelPoint, UiTheme.TextSecondary);
                }
            }
        }
    }
}

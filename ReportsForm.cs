using System;
using System.Drawing;
using System.Windows.Forms;

namespace gym_mangment_system
{
    public partial class ReportsForm : Form
    {
        private int[] chartValues = new int[0];
        private string[] chartLabels = new string[0];

        public ReportsForm()
        {
            InitializeComponent();
            ApplyVisualStyles();
            SeedForm();
            BindEvents();
        }

        private void ApplyVisualStyles()
        {
            UiTheme.ApplyFormStyle(this);
            UiTheme.StyleCard(headerPanel, 24);
            UiTheme.StyleCard(pnlRev, 20);
            UiTheme.StyleCard(pnlSubs, 20);
            UiTheme.StyleCard(pnlStore, 20);
            UiTheme.StyleCard(pnlChart, 24);
            UiTheme.StyleCard(highlightsPanel, 24);
            UiTheme.StyleComboBox(cmbPeriod);
            UiTheme.StylePrimaryButton(btnExport);
            UiTheme.StyleListBox(listHighlights);

            UiTheme.StyleMetricValue(lblRevVal, UiTheme.Success);
            UiTheme.StyleMetricValue(lblSubsVal, UiTheme.Accent);
            UiTheme.StyleMetricValue(lblStoreVal, UiTheme.TextPrimary);
            pnlChart.Paint += ChartPanel_Paint;
        }

        private void SeedForm()
        {
            cmbPeriod.Items.AddRange(new object[]
            {
                "آخر 7 أيام",
                "آخر 30 يوماً",
                "هذا العام"
            });
            cmbPeriod.SelectedIndex = 1;
            UpdateReportContent();
        }

        private void BindEvents()
        {
            cmbPeriod.SelectedIndexChanged += (s, e) => UpdateReportContent();
            btnExport.Click += (s, e) => MessageBox.Show("تم تجهيز نسخة PDF من التقرير بالتنسيق الجديد.", "تصدير التقرير", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateReportContent()
        {
            string selectedPeriod = cmbPeriod.SelectedItem == null ? "آخر 30 يوماً" : cmbPeriod.SelectedItem.ToString();

            if (selectedPeriod == "آخر 7 أيام")
            {
                lblRevVal.Text = "3,480 د.ل";
                lblSubsVal.Text = "9 عمليات";
                lblStoreVal.Text = "1,120 د.ل";
                chartValues = new[] { 32, 28, 45, 38, 52, 49, 57 };
                chartLabels = new[] { "السبت", "الأحد", "الاثن", "الثلا", "الأرب", "الخمي", "الجمع" };
                SetHighlights(new[]
                {
                    "الأعلى مبيعاً: بروتين واي",
                    "2 اشتراك VIP جديد",
                    "تحسن المبيعات بنسبة 14%",
                    "أفضل يوم: الجمعة"
                });
            }
            else if (selectedPeriod == "هذا العام")
            {
                lblRevVal.Text = "108,900 د.ل";
                lblSubsVal.Text = "284 عملية";
                lblStoreVal.Text = "36,400 د.ل";
                chartValues = new[] { 62, 70, 68, 83, 88, 96, 102, 111 };
                chartLabels = new[] { "ينا", "فبر", "مار", "أبر", "ماي", "يون", "يول", "أغس" };
                SetHighlights(new[]
                {
                    "أعلى شهر: أغسطس",
                    "نمو قوي في الاشتراكات السنوية",
                    "المتجر يمثل 33% من الدخل",
                    "معدل الاحتفاظ بالمشتركين مستقر"
                });
            }
            else
            {
                lblRevVal.Text = "12,450 د.ل";
                lblSubsVal.Text = "34 عملية";
                lblStoreVal.Text = "5,120 د.ل";
                chartValues = new[] { 48, 54, 58, 66, 70, 82 };
                chartLabels = new[] { "أسب1", "أسب2", "أسب3", "أسب4", "أسب5", "أسب6" };
                SetHighlights(new[]
                {
                    "الاشتراكات الشهرية هي الأكثر طلباً",
                    "زيادة واضحة في مبيعات الإكسسوارات",
                    "أفضل أسبوع كان الأسبوع الأخير",
                    "تراجع بسيط في المعلقات المالية"
                });
            }

            pnlChart.Invalidate();
        }

        private void SetHighlights(string[] items)
        {
            listHighlights.Items.Clear();
            listHighlights.Items.AddRange(items);
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bounds = new Rectangle(34, 98, pnlChart.ClientSize.Width - 68, pnlChart.ClientSize.Height - 132);
            if (bounds.Width <= 0 || bounds.Height <= 0 || chartValues.Length == 0)
            {
                return;
            }

            using (Pen gridPen = new Pen(UiTheme.Border))
            using (SolidBrush barBrush = new SolidBrush(UiTheme.Accent))
            using (SolidBrush labelBrush = new SolidBrush(UiTheme.TextSecondary))
            using (SolidBrush valueBrush = new SolidBrush(UiTheme.TextPrimary))
            {
                int maxValue = 0;
                foreach (int value in chartValues)
                {
                    if (value > maxValue)
                    {
                        maxValue = value;
                    }
                }

                for (int i = 0; i <= 4; i++)
                {
                    int y = bounds.Top + ((bounds.Height / 4) * i);
                    e.Graphics.DrawLine(gridPen, bounds.Left, y, bounds.Right, y);
                }

                int gap = 14;
                int barWidth = (bounds.Width - (gap * (chartValues.Length - 1))) / chartValues.Length;

                for (int i = 0; i < chartValues.Length; i++)
                {
                    int barHeight = (int)((float)chartValues[i] / maxValue * (bounds.Height - 20));
                    int x = bounds.Left + ((barWidth + gap) * i);
                    int y = bounds.Bottom - barHeight;

                    Rectangle barRect = new Rectangle(x, y, barWidth, barHeight);
                    e.Graphics.FillRectangle(barBrush, barRect);

                    Rectangle labelRect = new Rectangle(x - 6, bounds.Bottom + 8, barWidth + 12, 20);
                    TextRenderer.DrawText(e.Graphics, chartLabels[i], new Font("Segoe UI", 9F, FontStyle.Regular), labelRect, UiTheme.TextSecondary, TextFormatFlags.HorizontalCenter);

                    Rectangle valueRect = new Rectangle(x - 8, y - 24, barWidth + 16, 20);
                    TextRenderer.DrawText(e.Graphics, chartValues[i].ToString(), new Font("Segoe UI", 9F, FontStyle.Bold), valueRect, UiTheme.TextPrimary, TextFormatFlags.HorizontalCenter);
                }
            }
        }
    }
}

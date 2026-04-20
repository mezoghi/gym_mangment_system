namespace gym_mangment_system
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.ComboBox cmbPeriod;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.TableLayoutPanel tlpMetrics;
        private System.Windows.Forms.Panel pnlRev;
        private System.Windows.Forms.Label lblRevVal;
        private System.Windows.Forms.Label lblRevT;
        private System.Windows.Forms.Panel pnlSubs;
        private System.Windows.Forms.Label lblSubsVal;
        private System.Windows.Forms.Label lblSubsT;
        private System.Windows.Forms.Panel pnlStore;
        private System.Windows.Forms.Label lblStoreVal;
        private System.Windows.Forms.Label lblStoreT;
        private System.Windows.Forms.TableLayoutPanel bodyLayout;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartHeading;
        private System.Windows.Forms.Label lblChartSubtitle;
        private System.Windows.Forms.Panel highlightsPanel;
        private System.Windows.Forms.Label lblHighlightsTitle;
        private System.Windows.Forms.ListBox listHighlights;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.cmbPeriod = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpMetrics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStore = new System.Windows.Forms.Panel();
            this.lblStoreVal = new System.Windows.Forms.Label();
            this.lblStoreT = new System.Windows.Forms.Label();
            this.pnlSubs = new System.Windows.Forms.Panel();
            this.lblSubsVal = new System.Windows.Forms.Label();
            this.lblSubsT = new System.Windows.Forms.Label();
            this.pnlRev = new System.Windows.Forms.Panel();
            this.lblRevVal = new System.Windows.Forms.Label();
            this.lblRevT = new System.Windows.Forms.Label();
            this.bodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblChartSubtitle = new System.Windows.Forms.Label();
            this.lblChartHeading = new System.Windows.Forms.Label();
            this.highlightsPanel = new System.Windows.Forms.Panel();
            this.listHighlights = new System.Windows.Forms.ListBox();
            this.lblHighlightsTitle = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.tlpMetrics.SuspendLayout();
            this.pnlStore.SuspendLayout();
            this.pnlSubs.SuspendLayout();
            this.pnlRev.SuspendLayout();
            this.bodyLayout.SuspendLayout();
            this.pnlChart.SuspendLayout();
            this.highlightsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.tlpMetrics, 0, 1);
            this.rootLayout.Controls.Add(this.bodyLayout, 0, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(24, 24);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(1032, 622);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.btnExport);
            this.headerPanel.Controls.Add(this.cmbPeriod);
            this.headerPanel.Controls.Add(this.lblPeriod);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1032, 94);
            this.headerPanel.TabIndex = 0;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(28, 28);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(172, 38);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "تصدير التقرير";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // cmbPeriod
            // 
            this.cmbPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriod.FormattingEnabled = true;
            this.cmbPeriod.Location = new System.Drawing.Point(222, 34);
            this.cmbPeriod.Name = "cmbPeriod";
            this.cmbPeriod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbPeriod.Size = new System.Drawing.Size(150, 25);
            this.cmbPeriod.TabIndex = 3;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(381, 37);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPeriod.Size = new System.Drawing.Size(78, 19);
            this.lblPeriod.TabIndex = 2;
            this.lblPeriod.Text = "الفترة الزمنية";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(495, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubtitle.Size = new System.Drawing.Size(509, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "تحليل أوضح للأداء المالي والاشتراكات مع ملخص سريع للمؤشرات المهمة.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(596, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitle.Size = new System.Drawing.Size(408, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التقارير المالية";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlpMetrics
            // 
            this.tlpMetrics.ColumnCount = 3;
            this.tlpMetrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpMetrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpMetrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpMetrics.Controls.Add(this.pnlStore, 2, 0);
            this.tlpMetrics.Controls.Add(this.pnlSubs, 1, 0);
            this.tlpMetrics.Controls.Add(this.pnlRev, 0, 0);
            this.tlpMetrics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMetrics.Location = new System.Drawing.Point(0, 110);
            this.tlpMetrics.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.tlpMetrics.Name = "tlpMetrics";
            this.tlpMetrics.RowCount = 1;
            this.tlpMetrics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMetrics.Size = new System.Drawing.Size(1032, 126);
            this.tlpMetrics.TabIndex = 1;
            // 
            // pnlStore
            // 
            this.pnlStore.Controls.Add(this.lblStoreVal);
            this.pnlStore.Controls.Add(this.lblStoreT);
            this.pnlStore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStore.Location = new System.Drawing.Point(0, 0);
            this.pnlStore.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.pnlStore.Name = "pnlStore";
            this.pnlStore.Size = new System.Drawing.Size(332, 126);
            this.pnlStore.TabIndex = 2;
            // 
            // lblStoreVal
            // 
            this.lblStoreVal.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoreVal.Location = new System.Drawing.Point(28, 55);
            this.lblStoreVal.Name = "lblStoreVal";
            this.lblStoreVal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStoreVal.Size = new System.Drawing.Size(276, 38);
            this.lblStoreVal.TabIndex = 1;
            this.lblStoreVal.Text = "5,120 د.ل";
            this.lblStoreVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStoreT
            // 
            this.lblStoreT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStoreT.Location = new System.Drawing.Point(28, 26);
            this.lblStoreT.Name = "lblStoreT";
            this.lblStoreT.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStoreT.Size = new System.Drawing.Size(276, 24);
            this.lblStoreT.TabIndex = 0;
            this.lblStoreT.Text = "مبيعات المتجر";
            this.lblStoreT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlSubs
            // 
            this.pnlSubs.Controls.Add(this.lblSubsVal);
            this.pnlSubs.Controls.Add(this.lblSubsT);
            this.pnlSubs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubs.Location = new System.Drawing.Point(344, 0);
            this.pnlSubs.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.pnlSubs.Name = "pnlSubs";
            this.pnlSubs.Size = new System.Drawing.Size(332, 126);
            this.pnlSubs.TabIndex = 1;
            // 
            // lblSubsVal
            // 
            this.lblSubsVal.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubsVal.Location = new System.Drawing.Point(28, 55);
            this.lblSubsVal.Name = "lblSubsVal";
            this.lblSubsVal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubsVal.Size = new System.Drawing.Size(276, 38);
            this.lblSubsVal.TabIndex = 1;
            this.lblSubsVal.Text = "34 عملية";
            this.lblSubsVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubsT
            // 
            this.lblSubsT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubsT.Location = new System.Drawing.Point(28, 26);
            this.lblSubsT.Name = "lblSubsT";
            this.lblSubsT.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubsT.Size = new System.Drawing.Size(276, 24);
            this.lblSubsT.TabIndex = 0;
            this.lblSubsT.Text = "حركات الاشتراكات";
            this.lblSubsT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlRev
            // 
            this.pnlRev.Controls.Add(this.lblRevVal);
            this.pnlRev.Controls.Add(this.lblRevT);
            this.pnlRev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRev.Location = new System.Drawing.Point(688, 0);
            this.pnlRev.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRev.Name = "pnlRev";
            this.pnlRev.Size = new System.Drawing.Size(344, 126);
            this.pnlRev.TabIndex = 0;
            // 
            // lblRevVal
            // 
            this.lblRevVal.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRevVal.Location = new System.Drawing.Point(28, 55);
            this.lblRevVal.Name = "lblRevVal";
            this.lblRevVal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRevVal.Size = new System.Drawing.Size(288, 38);
            this.lblRevVal.TabIndex = 1;
            this.lblRevVal.Text = "12,450 د.ل";
            this.lblRevVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRevT
            // 
            this.lblRevT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblRevT.Location = new System.Drawing.Point(28, 26);
            this.lblRevT.Name = "lblRevT";
            this.lblRevT.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRevT.Size = new System.Drawing.Size(288, 24);
            this.lblRevT.TabIndex = 0;
            this.lblRevT.Text = "إجمالي الإيرادات";
            this.lblRevT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bodyLayout
            // 
            this.bodyLayout.ColumnCount = 2;
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.bodyLayout.Controls.Add(this.pnlChart, 0, 0);
            this.bodyLayout.Controls.Add(this.highlightsPanel, 1, 0);
            this.bodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyLayout.Location = new System.Drawing.Point(0, 252);
            this.bodyLayout.Margin = new System.Windows.Forms.Padding(0);
            this.bodyLayout.Name = "bodyLayout";
            this.bodyLayout.RowCount = 1;
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyLayout.Size = new System.Drawing.Size(1032, 370);
            this.bodyLayout.TabIndex = 2;
            // 
            // pnlChart
            // 
            this.pnlChart.Controls.Add(this.lblChartSubtitle);
            this.pnlChart.Controls.Add(this.lblChartHeading);
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Location = new System.Drawing.Point(330, 0);
            this.pnlChart.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(686, 370);
            this.pnlChart.TabIndex = 0;
            // 
            // lblChartSubtitle
            // 
            this.lblChartSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblChartSubtitle.Location = new System.Drawing.Point(32, 54);
            this.lblChartSubtitle.Name = "lblChartSubtitle";
            this.lblChartSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblChartSubtitle.Size = new System.Drawing.Size(622, 22);
            this.lblChartSubtitle.TabIndex = 1;
            this.lblChartSubtitle.Text = "المقارنة المرئية تساعد على فهم تغير الأداء بين الفترات بشكل أسرع.";
            this.lblChartSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblChartHeading
            // 
            this.lblChartHeading.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChartHeading.Location = new System.Drawing.Point(32, 22);
            this.lblChartHeading.Name = "lblChartHeading";
            this.lblChartHeading.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblChartHeading.Size = new System.Drawing.Size(622, 28);
            this.lblChartHeading.TabIndex = 0;
            this.lblChartHeading.Text = "اتجاه الأداء";
            this.lblChartHeading.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // highlightsPanel
            // 
            this.highlightsPanel.Controls.Add(this.listHighlights);
            this.highlightsPanel.Controls.Add(this.lblHighlightsTitle);
            this.highlightsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.highlightsPanel.Location = new System.Drawing.Point(0, 0);
            this.highlightsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.highlightsPanel.Name = "highlightsPanel";
            this.highlightsPanel.Size = new System.Drawing.Size(314, 370);
            this.highlightsPanel.TabIndex = 1;
            // 
            // listHighlights
            // 
            this.listHighlights.FormattingEnabled = true;
            this.listHighlights.ItemHeight = 17;
            this.listHighlights.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listHighlights.Location = new System.Drawing.Point(24, 64);
            this.listHighlights.Name = "listHighlights";
            this.listHighlights.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listHighlights.Size = new System.Drawing.Size(266, 276);
            this.listHighlights.TabIndex = 1;
            // 
            // lblHighlightsTitle
            // 
            this.lblHighlightsTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighlightsTitle.Location = new System.Drawing.Point(24, 22);
            this.lblHighlightsTitle.Name = "lblHighlightsTitle";
            this.lblHighlightsTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHighlightsTitle.Size = new System.Drawing.Size(266, 28);
            this.lblHighlightsTitle.TabIndex = 0;
            this.lblHighlightsTitle.Text = "أبرز الملاحظات";
            this.lblHighlightsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ReportsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1080, 670);
            this.Controls.Add(this.rootLayout);
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.Name = "ReportsForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "التقارير المالية";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.tlpMetrics.ResumeLayout(false);
            this.pnlStore.ResumeLayout(false);
            this.pnlSubs.ResumeLayout(false);
            this.pnlRev.ResumeLayout(false);
            this.bodyLayout.ResumeLayout(false);
            this.pnlChart.ResumeLayout(false);
            this.highlightsPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

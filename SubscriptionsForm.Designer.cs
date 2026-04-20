namespace gym_mangment_system
{
    partial class SubscriptionsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel toolbarPanel;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox cmbPlanFilter;
        private System.Windows.Forms.Button btnAddMonth;
        private System.Windows.Forms.Button btnAddYear;
        private System.Windows.Forms.Button btnAddVIP;
        private System.Windows.Forms.Panel gridPanel;
        private System.Windows.Forms.DataGridView gridSubs;
        private System.Windows.Forms.Label lblFooter;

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
            this.lblCount = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.toolbarPanel = new System.Windows.Forms.Panel();
            this.btnAddVIP = new System.Windows.Forms.Button();
            this.btnAddYear = new System.Windows.Forms.Button();
            this.btnAddMonth = new System.Windows.Forms.Button();
            this.cmbPlanFilter = new System.Windows.Forms.ComboBox();
            this.lblPlan = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.gridPanel = new System.Windows.Forms.Panel();
            this.gridSubs = new System.Windows.Forms.DataGridView();
            this.lblFooter = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.toolbarPanel.SuspendLayout();
            this.gridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSubs)).BeginInit();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.toolbarPanel, 0, 1);
            this.rootLayout.Controls.Add(this.gridPanel, 0, 2);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(24, 24);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(972, 592);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblCount);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(972, 94);
            this.headerPanel.TabIndex = 0;
            // 
            // lblCount
            // 
            this.lblCount.Location = new System.Drawing.Point(28, 30);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(208, 28);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "إجمالي المشتركين";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(280, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubtitle.Size = new System.Drawing.Size(664, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "راجع الاشتراكات الحالية، صفِّ المشتركين حسب نوع الباقة، واتخذ الإجراءات الأساسية ب" +
    "سرعة.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(536, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitle.Size = new System.Drawing.Size(408, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "إدارة الاشتراكات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolbarPanel
            // 
            this.toolbarPanel.Controls.Add(this.btnAddVIP);
            this.toolbarPanel.Controls.Add(this.btnAddYear);
            this.toolbarPanel.Controls.Add(this.btnAddMonth);
            this.toolbarPanel.Controls.Add(this.cmbPlanFilter);
            this.toolbarPanel.Controls.Add(this.lblPlan);
            this.toolbarPanel.Controls.Add(this.txtSearch);
            this.toolbarPanel.Controls.Add(this.lblSearch);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarPanel.Location = new System.Drawing.Point(0, 110);
            this.toolbarPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.Size = new System.Drawing.Size(972, 68);
            this.toolbarPanel.TabIndex = 1;
            // 
            // btnAddVIP
            // 
            this.btnAddVIP.Location = new System.Drawing.Point(28, 18);
            this.btnAddVIP.Name = "btnAddVIP";
            this.btnAddVIP.Size = new System.Drawing.Size(128, 34);
            this.btnAddVIP.TabIndex = 6;
            this.btnAddVIP.Text = "إضافة VIP";
            this.btnAddVIP.UseVisualStyleBackColor = true;
            // 
            // btnAddYear
            // 
            this.btnAddYear.Location = new System.Drawing.Point(168, 18);
            this.btnAddYear.Name = "btnAddYear";
            this.btnAddYear.Size = new System.Drawing.Size(128, 34);
            this.btnAddYear.TabIndex = 5;
            this.btnAddYear.Text = "إضافة سنوي";
            this.btnAddYear.UseVisualStyleBackColor = true;
            // 
            // btnAddMonth
            // 
            this.btnAddMonth.Location = new System.Drawing.Point(308, 18);
            this.btnAddMonth.Name = "btnAddMonth";
            this.btnAddMonth.Size = new System.Drawing.Size(128, 34);
            this.btnAddMonth.TabIndex = 4;
            this.btnAddMonth.Text = "إضافة شهري";
            this.btnAddMonth.UseVisualStyleBackColor = true;
            // 
            // cmbPlanFilter
            // 
            this.cmbPlanFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlanFilter.FormattingEnabled = true;
            this.cmbPlanFilter.Location = new System.Drawing.Point(466, 22);
            this.cmbPlanFilter.Name = "cmbPlanFilter";
            this.cmbPlanFilter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbPlanFilter.Size = new System.Drawing.Size(150, 25);
            this.cmbPlanFilter.TabIndex = 3;
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(625, 25);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPlan.Size = new System.Drawing.Size(68, 19);
            this.lblPlan.TabIndex = 2;
            this.lblPlan.Text = "نوع الباقة";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(708, 21);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSearch.Size = new System.Drawing.Size(188, 25);
            this.txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(905, 24);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSearch.Size = new System.Drawing.Size(42, 19);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "بحث";
            // 
            // gridPanel
            // 
            this.gridPanel.Controls.Add(this.gridSubs);
            this.gridPanel.Controls.Add(this.lblFooter);
            this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPanel.Location = new System.Drawing.Point(0, 194);
            this.gridPanel.Margin = new System.Windows.Forms.Padding(0);
            this.gridPanel.Name = "gridPanel";
            this.gridPanel.Padding = new System.Windows.Forms.Padding(20);
            this.gridPanel.Size = new System.Drawing.Size(972, 398);
            this.gridPanel.TabIndex = 2;
            // 
            // gridSubs
            // 
            this.gridSubs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSubs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSubs.Location = new System.Drawing.Point(20, 20);
            this.gridSubs.Name = "gridSubs";
            this.gridSubs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gridSubs.Size = new System.Drawing.Size(932, 325);
            this.gridSubs.TabIndex = 0;
            // 
            // lblFooter
            // 
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblFooter.Location = new System.Drawing.Point(20, 345);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFooter.Size = new System.Drawing.Size(932, 33);
            this.lblFooter.TabIndex = 1;
            this.lblFooter.Text = "يمكنك البحث بالاسم أو رقم العضوية وتصفية النتائج حسب نوع الباقة.";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // SubscriptionsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1020, 640);
            this.Controls.Add(this.rootLayout);
            this.MinimumSize = new System.Drawing.Size(920, 560);
            this.Name = "SubscriptionsForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "إدارة الاشتراكات";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.toolbarPanel.ResumeLayout(false);
            this.toolbarPanel.PerformLayout();
            this.gridPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSubs)).EndInit();
            this.ResumeLayout(false);

        }
    }
}

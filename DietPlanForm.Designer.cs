namespace gym_mangment_system
{
    partial class DietPlanForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.TableLayoutPanel contentLayout;
        private System.Windows.Forms.Panel ingredientsPanel;
        private System.Windows.Forms.Label lblIngTitle;
        private System.Windows.Forms.ListBox listIng;
        private System.Windows.Forms.Panel editorPanel;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.TextBox txtClient;
        private System.Windows.Forms.Label lblGoal;
        private System.Windows.Forms.ComboBox cmbGoal;
        private System.Windows.Forms.Label lblFood;
        private System.Windows.Forms.TextBox txtFood;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtComments;
        private System.Windows.Forms.Button btnSavePlan;
        private System.Windows.Forms.Button btnWhatsApp;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.ListBox listHistory;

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
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.ingredientsPanel = new System.Windows.Forms.Panel();
            this.listIng = new System.Windows.Forms.ListBox();
            this.lblIngTitle = new System.Windows.Forms.Label();
            this.editorPanel = new System.Windows.Forms.Panel();
            this.listHistory = new System.Windows.Forms.ListBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.btnWhatsApp = new System.Windows.Forms.Button();
            this.btnSavePlan = new System.Windows.Forms.Button();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtFood = new System.Windows.Forms.TextBox();
            this.lblFood = new System.Windows.Forms.Label();
            this.cmbGoal = new System.Windows.Forms.ComboBox();
            this.lblGoal = new System.Windows.Forms.Label();
            this.txtClient = new System.Windows.Forms.TextBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.contentLayout.SuspendLayout();
            this.ingredientsPanel.SuspendLayout();
            this.editorPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.contentLayout, 0, 1);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(24, 24);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 2;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(992, 632);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(992, 88);
            this.headerPanel.TabIndex = 0;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(302, 44);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(662, 22);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "ابنِ خطة غذائية واضحة، أضف الملاحظات، ثم احفظها أو شاركها مع العميل مباشرة.";
            this.lblHeaderSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.Location = new System.Drawing.Point(556, 16);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeaderTitle.Size = new System.Drawing.Size(408, 40);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "منشئ الخطة الغذائية";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // contentLayout
            // 
            this.contentLayout.ColumnCount = 2;
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
            this.contentLayout.Controls.Add(this.ingredientsPanel, 0, 0);
            this.contentLayout.Controls.Add(this.editorPanel, 1, 0);
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.Location = new System.Drawing.Point(0, 104);
            this.contentLayout.Margin = new System.Windows.Forms.Padding(0);
            this.contentLayout.Name = "contentLayout";
            this.contentLayout.RowCount = 1;
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentLayout.Size = new System.Drawing.Size(992, 528);
            this.contentLayout.TabIndex = 1;
            // 
            // ingredientsPanel
            // 
            this.ingredientsPanel.Controls.Add(this.listIng);
            this.ingredientsPanel.Controls.Add(this.lblIngTitle);
            this.ingredientsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ingredientsPanel.Location = new System.Drawing.Point(655, 0);
            this.ingredientsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.ingredientsPanel.Name = "ingredientsPanel";
            this.ingredientsPanel.Size = new System.Drawing.Size(321, 528);
            this.ingredientsPanel.TabIndex = 0;
            // 
            // listIng
            // 
            this.listIng.FormattingEnabled = true;
            this.listIng.ItemHeight = 17;
            this.listIng.Items.AddRange(new object[] {
            "شوفان",
            "حليب خالي الدسم",
            "بروتين مصل اللبن",
            "تفاح",
            "موز",
            "لوز",
            "زبادي يوناني",
            "صدور دجاج",
            "أرز بني",
            "بطاطا حلوة",
            "تونة",
            "بروكلي"});
            this.listIng.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listIng.Location = new System.Drawing.Point(24, 72);
            this.listIng.Name = "listIng";
            this.listIng.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listIng.Size = new System.Drawing.Size(273, 429);
            this.listIng.TabIndex = 1;
            // 
            // lblIngTitle
            // 
            this.lblIngTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngTitle.Location = new System.Drawing.Point(24, 22);
            this.lblIngTitle.Name = "lblIngTitle";
            this.lblIngTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblIngTitle.Size = new System.Drawing.Size(273, 28);
            this.lblIngTitle.TabIndex = 0;
            this.lblIngTitle.Text = "مكونات مقترحة";
            this.lblIngTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // editorPanel
            // 
            this.editorPanel.Controls.Add(this.listHistory);
            this.editorPanel.Controls.Add(this.lblHistory);
            this.editorPanel.Controls.Add(this.btnWhatsApp);
            this.editorPanel.Controls.Add(this.btnSavePlan);
            this.editorPanel.Controls.Add(this.txtComments);
            this.editorPanel.Controls.Add(this.lblDesc);
            this.editorPanel.Controls.Add(this.txtFood);
            this.editorPanel.Controls.Add(this.lblFood);
            this.editorPanel.Controls.Add(this.cmbGoal);
            this.editorPanel.Controls.Add(this.lblGoal);
            this.editorPanel.Controls.Add(this.txtClient);
            this.editorPanel.Controls.Add(this.lblClient);
            this.editorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorPanel.Location = new System.Drawing.Point(0, 0);
            this.editorPanel.Margin = new System.Windows.Forms.Padding(0);
            this.editorPanel.Name = "editorPanel";
            this.editorPanel.Size = new System.Drawing.Size(639, 528);
            this.editorPanel.TabIndex = 1;
            // 
            // listHistory
            // 
            this.listHistory.FormattingEnabled = true;
            this.listHistory.ItemHeight = 17;
            this.listHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listHistory.Location = new System.Drawing.Point(24, 414);
            this.listHistory.Name = "listHistory";
            this.listHistory.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listHistory.Size = new System.Drawing.Size(591, 89);
            this.listHistory.TabIndex = 11;
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistory.Location = new System.Drawing.Point(499, 387);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHistory.Size = new System.Drawing.Size(116, 20);
            this.lblHistory.TabIndex = 10;
            this.lblHistory.Text = "آخر العمليات";
            // 
            // btnWhatsApp
            // 
            this.btnWhatsApp.Location = new System.Drawing.Point(24, 330);
            this.btnWhatsApp.Name = "btnWhatsApp";
            this.btnWhatsApp.Size = new System.Drawing.Size(286, 42);
            this.btnWhatsApp.TabIndex = 9;
            this.btnWhatsApp.Text = "إرسال عبر WhatsApp";
            this.btnWhatsApp.UseVisualStyleBackColor = true;
            this.btnWhatsApp.Click += new System.EventHandler(this.BtnWhatsApp_Click);
            // 
            // btnSavePlan
            // 
            this.btnSavePlan.Location = new System.Drawing.Point(329, 330);
            this.btnSavePlan.Name = "btnSavePlan";
            this.btnSavePlan.Size = new System.Drawing.Size(286, 42);
            this.btnSavePlan.TabIndex = 8;
            this.btnSavePlan.Text = "حفظ الخطة";
            this.btnSavePlan.UseVisualStyleBackColor = true;
            // 
            // txtComments
            // 
            this.txtComments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtComments.Location = new System.Drawing.Point(24, 212);
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtComments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComments.Size = new System.Drawing.Size(591, 94);
            this.txtComments.TabIndex = 7;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesc.Location = new System.Drawing.Point(502, 184);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDesc.Size = new System.Drawing.Size(113, 19);
            this.lblDesc.TabIndex = 6;
            this.lblDesc.Text = "ملاحظات المدرب";
            // 
            // txtFood
            // 
            this.txtFood.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFood.Location = new System.Drawing.Point(24, 94);
            this.txtFood.Multiline = true;
            this.txtFood.Name = "txtFood";
            this.txtFood.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFood.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFood.Size = new System.Drawing.Size(591, 74);
            this.txtFood.TabIndex = 5;
            // 
            // lblFood
            // 
            this.lblFood.AutoSize = true;
            this.lblFood.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFood.Location = new System.Drawing.Point(504, 66);
            this.lblFood.Name = "lblFood";
            this.lblFood.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFood.Size = new System.Drawing.Size(111, 19);
            this.lblFood.TabIndex = 4;
            this.lblFood.Text = "محتوى الخطة";
            // 
            // cmbGoal
            // 
            this.cmbGoal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGoal.FormattingEnabled = true;
            this.cmbGoal.Location = new System.Drawing.Point(24, 24);
            this.cmbGoal.Name = "cmbGoal";
            this.cmbGoal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbGoal.Size = new System.Drawing.Size(180, 25);
            this.cmbGoal.TabIndex = 3;
            // 
            // lblGoal
            // 
            this.lblGoal.AutoSize = true;
            this.lblGoal.Location = new System.Drawing.Point(216, 27);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblGoal.Size = new System.Drawing.Size(41, 19);
            this.lblGoal.TabIndex = 2;
            this.lblGoal.Text = "الهدف";
            // 
            // txtClient
            // 
            this.txtClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtClient.Location = new System.Drawing.Point(335, 24);
            this.txtClient.Name = "txtClient";
            this.txtClient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtClient.Size = new System.Drawing.Size(220, 25);
            this.txtClient.TabIndex = 1;
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(567, 27);
            this.lblClient.Name = "lblClient";
            this.lblClient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblClient.Size = new System.Drawing.Size(48, 19);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "العميل";
            // 
            // DietPlanForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.Controls.Add(this.rootLayout);
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.Name = "DietPlanForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "منشئ الخطة الغذائية";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.contentLayout.ResumeLayout(false);
            this.ingredientsPanel.ResumeLayout(false);
            this.editorPanel.ResumeLayout(false);
            this.editorPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}

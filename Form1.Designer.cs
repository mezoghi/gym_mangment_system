namespace gym_mangment_system
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel heroPanel;
        private System.Windows.Forms.Label lblHeroBadge;
        private System.Windows.Forms.Label lblHeroTitle;
        private System.Windows.Forms.Label lblHeroSubtitle;
        private System.Windows.Forms.Label lblFeature1;
        private System.Windows.Forms.Label lblFeature2;
        private System.Windows.Forms.Label lblFeature3;
        private System.Windows.Forms.Panel pnlHeroStats;
        private System.Windows.Forms.Label lblHeroStatsCaption;
        private System.Windows.Forms.Label lblHeroStatsValue;
        private System.Windows.Forms.Panel authPanel;
        private System.Windows.Forms.TableLayoutPanel authLayout;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.LinkLabel lnkForgot;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblSupport;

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
            this.heroPanel = new System.Windows.Forms.Panel();
            this.pnlHeroStats = new System.Windows.Forms.Panel();
            this.lblHeroStatsValue = new System.Windows.Forms.Label();
            this.lblHeroStatsCaption = new System.Windows.Forms.Label();
            this.lblFeature3 = new System.Windows.Forms.Label();
            this.lblFeature2 = new System.Windows.Forms.Label();
            this.lblFeature1 = new System.Windows.Forms.Label();
            this.lblHeroSubtitle = new System.Windows.Forms.Label();
            this.lblHeroTitle = new System.Windows.Forms.Label();
            this.lblHeroBadge = new System.Windows.Forms.Label();
            this.authPanel = new System.Windows.Forms.Panel();
            this.authLayout = new System.Windows.Forms.TableLayoutPanel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.lblSupport = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lnkForgot = new System.Windows.Forms.LinkLabel();
            this.chkRemember = new System.Windows.Forms.CheckBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.heroPanel.SuspendLayout();
            this.pnlHeroStats.SuspendLayout();
            this.authPanel.SuspendLayout();
            this.authLayout.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 2;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.rootLayout.Controls.Add(this.heroPanel, 0, 0);
            this.rootLayout.Controls.Add(this.authPanel, 1, 0);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 1;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(1080, 680);
            this.rootLayout.TabIndex = 0;
            // 
            // heroPanel
            // 
            this.heroPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.heroPanel.Controls.Add(this.pnlHeroStats);
            this.heroPanel.Controls.Add(this.lblFeature3);
            this.heroPanel.Controls.Add(this.lblFeature2);
            this.heroPanel.Controls.Add(this.lblFeature1);
            this.heroPanel.Controls.Add(this.lblHeroSubtitle);
            this.heroPanel.Controls.Add(this.lblHeroTitle);
            this.heroPanel.Controls.Add(this.lblHeroBadge);
            this.heroPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.heroPanel.Location = new System.Drawing.Point(0, 0);
            this.heroPanel.Margin = new System.Windows.Forms.Padding(0);
            this.heroPanel.Name = "heroPanel";
            this.heroPanel.Padding = new System.Windows.Forms.Padding(42, 48, 42, 48);
            this.heroPanel.Size = new System.Drawing.Size(453, 680);
            this.heroPanel.TabIndex = 0;
            // 
            // pnlHeroStats
            // 
            this.pnlHeroStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlHeroStats.Controls.Add(this.lblHeroStatsValue);
            this.pnlHeroStats.Controls.Add(this.lblHeroStatsCaption);
            this.pnlHeroStats.Location = new System.Drawing.Point(42, 530);
            this.pnlHeroStats.Name = "pnlHeroStats";
            this.pnlHeroStats.Padding = new System.Windows.Forms.Padding(20);
            this.pnlHeroStats.Size = new System.Drawing.Size(320, 96);
            this.pnlHeroStats.TabIndex = 6;
            // 
            // lblHeroStatsValue
            // 
            this.lblHeroStatsValue.AutoSize = true;
            this.lblHeroStatsValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeroStatsValue.ForeColor = System.Drawing.Color.White;
            this.lblHeroStatsValue.Location = new System.Drawing.Point(188, 48);
            this.lblHeroStatsValue.Name = "lblHeroStatsValue";
            this.lblHeroStatsValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeroStatsValue.Size = new System.Drawing.Size(109, 32);
            this.lblHeroStatsValue.TabIndex = 1;
            this.lblHeroStatsValue.Text = "+245 نشط";
            this.lblHeroStatsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeroStatsCaption
            // 
            this.lblHeroStatsCaption.AutoSize = true;
            this.lblHeroStatsCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeroStatsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.lblHeroStatsCaption.Location = new System.Drawing.Point(165, 20);
            this.lblHeroStatsCaption.Name = "lblHeroStatsCaption";
            this.lblHeroStatsCaption.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeroStatsCaption.Size = new System.Drawing.Size(132, 19);
            this.lblHeroStatsCaption.TabIndex = 0;
            this.lblHeroStatsCaption.Text = "المشتركون هذا الشهر";
            this.lblHeroStatsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFeature3
            // 
            this.lblFeature3.AutoSize = true;
            this.lblFeature3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeature3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblFeature3.Location = new System.Drawing.Point(73, 333);
            this.lblFeature3.Name = "lblFeature3";
            this.lblFeature3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFeature3.Size = new System.Drawing.Size(291, 20);
            this.lblFeature3.TabIndex = 5;
            this.lblFeature3.Text = "تقارير أوضح واتخاذ قرار أسرع بواجهة مرتبة.";
            this.lblFeature3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFeature2
            // 
            this.lblFeature2.AutoSize = true;
            this.lblFeature2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeature2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblFeature2.Location = new System.Drawing.Point(55, 295);
            this.lblFeature2.Name = "lblFeature2";
            this.lblFeature2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFeature2.Size = new System.Drawing.Size(309, 20);
            this.lblFeature2.TabIndex = 4;
            this.lblFeature2.Text = "إدارة الاشتراكات والمبيعات والتنبيهات من مكان واحد.";
            this.lblFeature2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFeature1
            // 
            this.lblFeature1.AutoSize = true;
            this.lblFeature1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeature1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblFeature1.Location = new System.Drawing.Point(58, 257);
            this.lblFeature1.Name = "lblFeature1";
            this.lblFeature1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFeature1.Size = new System.Drawing.Size(306, 20);
            this.lblFeature1.TabIndex = 3;
            this.lblFeature1.Text = "تجربة دخول بسيطة ومباشرة تقلل الأخطاء والتشتت.";
            this.lblFeature1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeroSubtitle
            // 
            this.lblHeroSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeroSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblHeroSubtitle.Location = new System.Drawing.Point(42, 136);
            this.lblHeroSubtitle.Name = "lblHeroSubtitle";
            this.lblHeroSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeroSubtitle.Size = new System.Drawing.Size(322, 91);
            this.lblHeroSubtitle.TabIndex = 2;
            this.lblHeroSubtitle.Text = "لوحة إدارة حديثة للصالات الرياضية تساعد الفريق على متابعة المشتركين والمبيعات والخط" +
    "ط الغذائية بسهولة ووضوح.";
            this.lblHeroSubtitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblHeroTitle
            // 
            this.lblHeroTitle.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeroTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeroTitle.Location = new System.Drawing.Point(42, 52);
            this.lblHeroTitle.Name = "lblHeroTitle";
            this.lblHeroTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeroTitle.Size = new System.Drawing.Size(322, 72);
            this.lblHeroTitle.TabIndex = 1;
            this.lblHeroTitle.Text = "GymPro Manager";
            this.lblHeroTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeroBadge
            // 
            this.lblHeroBadge.AutoSize = true;
            this.lblHeroBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeroBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.lblHeroBadge.Location = new System.Drawing.Point(235, 20);
            this.lblHeroBadge.Name = "lblHeroBadge";
            this.lblHeroBadge.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeroBadge.Size = new System.Drawing.Size(129, 17);
            this.lblHeroBadge.TabIndex = 0;
            this.lblHeroBadge.Text = "إدارة الصالة بوضوح أكبر";
            this.lblHeroBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // authPanel
            // 
            this.authPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.authPanel.Controls.Add(this.authLayout);
            this.authPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.authPanel.Location = new System.Drawing.Point(453, 0);
            this.authPanel.Margin = new System.Windows.Forms.Padding(0);
            this.authPanel.Name = "authPanel";
            this.authPanel.Size = new System.Drawing.Size(627, 680);
            this.authPanel.TabIndex = 1;
            // 
            // authLayout
            // 
            this.authLayout.ColumnCount = 3;
            this.authLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.authLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.authLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.authLayout.Controls.Add(this.mainPanel, 1, 1);
            this.authLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.authLayout.Location = new System.Drawing.Point(0, 0);
            this.authLayout.Name = "authLayout";
            this.authLayout.RowCount = 3;
            this.authLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.authLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.authLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.authLayout.Size = new System.Drawing.Size(627, 680);
            this.authLayout.TabIndex = 0;
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.lblSupport);
            this.mainPanel.Controls.Add(this.btnExit);
            this.mainPanel.Controls.Add(this.btnLogin);
            this.mainPanel.Controls.Add(this.lnkForgot);
            this.mainPanel.Controls.Add(this.chkRemember);
            this.mainPanel.Controls.Add(this.txtPass);
            this.mainPanel.Controls.Add(this.lblPass);
            this.mainPanel.Controls.Add(this.txtUser);
            this.mainPanel.Controls.Add(this.lblUser);
            this.mainPanel.Controls.Add(this.lblSubtitle);
            this.mainPanel.Controls.Add(this.lblTitle);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(112, 105);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(36);
            this.mainPanel.Size = new System.Drawing.Size(395, 470);
            this.mainPanel.TabIndex = 0;
            // 
            // lblSupport
            // 
            this.lblSupport.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSupport.Location = new System.Drawing.Point(49, 404);
            this.lblSupport.Name = "lblSupport";
            this.lblSupport.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSupport.Size = new System.Drawing.Size(297, 40);
            this.lblSupport.TabIndex = 10;
            this.lblSupport.Text = "تحتاج إلى مساعدة؟ تواصل مع مسؤول النظام لاستعادة الوصول أو تحديث بيانات الحساب.";
            this.lblSupport.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(49, 341);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(297, 44);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "إغلاق";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(49, 285);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(297, 44);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // lnkForgot
            // 
            this.lnkForgot.AutoSize = true;
            this.lnkForgot.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkForgot.Location = new System.Drawing.Point(44, 248);
            this.lnkForgot.Name = "lnkForgot";
            this.lnkForgot.Size = new System.Drawing.Size(107, 19);
            this.lnkForgot.TabIndex = 7;
            this.lnkForgot.TabStop = true;
            this.lnkForgot.Text = "نسيت كلمة المرور؟";
            // 
            // chkRemember
            // 
            this.chkRemember.AutoSize = true;
            this.chkRemember.Location = new System.Drawing.Point(247, 248);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkRemember.Size = new System.Drawing.Size(99, 23);
            this.chkRemember.TabIndex = 6;
            this.chkRemember.Text = "تذكر هذا الجهاز";
            this.chkRemember.UseVisualStyleBackColor = true;
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(49, 198);
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '•';
            this.txtPass.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPass.Size = new System.Drawing.Size(297, 26);
            this.txtPass.TabIndex = 5;
            this.txtPass.Text = "Admin@123";
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPass.Location = new System.Drawing.Point(259, 171);
            this.lblPass.Name = "lblPass";
            this.lblPass.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPass.Size = new System.Drawing.Size(87, 19);
            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "كلمة المرور";
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(49, 125);
            this.txtUser.Name = "txtUser";
            this.txtUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtUser.Size = new System.Drawing.Size(297, 26);
            this.txtUser.TabIndex = 3;
            this.txtUser.Text = "المدير";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.Location = new System.Drawing.Point(251, 98);
            this.lblUser.Name = "lblUser";
            this.lblUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblUser.Size = new System.Drawing.Size(95, 19);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "اسم المستخدم";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(49, 50);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubtitle.Size = new System.Drawing.Size(297, 41);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "أدخل بياناتك للوصول إلى لوحة التحكم ومتابعة العمليات اليومية بسهولة.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(185, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitle.Size = new System.Drawing.Size(161, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تسجيل الدخول";
            // 
            // Form1
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(1080, 680);
            this.Controls.Add(this.rootLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymPro Manager";
            this.rootLayout.ResumeLayout(false);
            this.heroPanel.ResumeLayout(false);
            this.heroPanel.PerformLayout();
            this.pnlHeroStats.ResumeLayout(false);
            this.pnlHeroStats.PerformLayout();
            this.authPanel.ResumeLayout(false);
            this.authLayout.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}

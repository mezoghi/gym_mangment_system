namespace gym_mangment_system
{
    partial class StoreForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDailySales;
        private System.Windows.Forms.TableLayoutPanel bodyLayout;
        private System.Windows.Forms.Panel catalogPanel;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.FlowLayoutPanel pnlProducts;
        private System.Windows.Forms.Panel cartPanel;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Label lblCartHint;
        private System.Windows.Forms.ListBox lbCart;
        private System.Windows.Forms.Label lblSubtotalCaption;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblTaxCaption;
        private System.Windows.Forms.Label lblTaxValue;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;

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
            this.lblDailySales = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.bodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.catalogPanel = new System.Windows.Forms.Panel();
            this.pnlProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cartPanel = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTaxValue = new System.Windows.Forms.Label();
            this.lblTaxCaption = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblSubtotalCaption = new System.Windows.Forms.Label();
            this.lbCart = new System.Windows.Forms.ListBox();
            this.lblCartHint = new System.Windows.Forms.Label();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.bodyLayout.SuspendLayout();
            this.catalogPanel.SuspendLayout();
            this.cartPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.bodyLayout, 0, 1);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(24, 24);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 2;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(1092, 652);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblDailySales);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1092, 94);
            this.headerPanel.TabIndex = 0;
            // 
            // lblDailySales
            // 
            this.lblDailySales.Location = new System.Drawing.Point(28, 30);
            this.lblDailySales.Name = "lblDailySales";
            this.lblDailySales.Size = new System.Drawing.Size(210, 28);
            this.lblDailySales.TabIndex = 2;
            this.lblDailySales.Text = "مبيعات اليوم";
            this.lblDailySales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(386, 46);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubtitle.Size = new System.Drawing.Size(678, 24);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "اعرض المنتجات بسرعة، أضفها إلى السلة، وراجع الإجمالي النهائي قبل إصدار الفاتورة.";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(634, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitle.Size = new System.Drawing.Size(430, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "المتجر ونقطة البيع";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bodyLayout
            // 
            this.bodyLayout.ColumnCount = 2;
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.bodyLayout.Controls.Add(this.catalogPanel, 0, 0);
            this.bodyLayout.Controls.Add(this.cartPanel, 1, 0);
            this.bodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyLayout.Location = new System.Drawing.Point(0, 110);
            this.bodyLayout.Margin = new System.Windows.Forms.Padding(0);
            this.bodyLayout.Name = "bodyLayout";
            this.bodyLayout.RowCount = 1;
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyLayout.Size = new System.Drawing.Size(1092, 542);
            this.bodyLayout.TabIndex = 1;
            // 
            // catalogPanel
            // 
            this.catalogPanel.Controls.Add(this.pnlProducts);
            this.catalogPanel.Controls.Add(this.cmbCategory);
            this.catalogPanel.Controls.Add(this.lblCategory);
            this.catalogPanel.Controls.Add(this.txtSearch);
            this.catalogPanel.Controls.Add(this.lblSearch);
            this.catalogPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.catalogPanel.Location = new System.Drawing.Point(394, 0);
            this.catalogPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.catalogPanel.Name = "catalogPanel";
            this.catalogPanel.Size = new System.Drawing.Size(682, 542);
            this.catalogPanel.TabIndex = 0;
            // 
            // pnlProducts
            // 
            this.pnlProducts.AutoScroll = true;
            this.pnlProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProducts.Location = new System.Drawing.Point(24, 82);
            this.pnlProducts.Name = "pnlProducts";
            this.pnlProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlProducts.Size = new System.Drawing.Size(634, 436);
            this.pnlProducts.TabIndex = 4;
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbCategory.Location = new System.Drawing.Point(24, 31);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbCategory.Size = new System.Drawing.Size(170, 25);
            this.cmbCategory.TabIndex = 3;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(205, 34);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCategory.Size = new System.Drawing.Size(58, 19);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "التصنيف";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(321, 31);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSearch.Size = new System.Drawing.Size(280, 25);
            this.txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearch.Location = new System.Drawing.Point(613, 34);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSearch.Size = new System.Drawing.Size(42, 19);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "بحث";
            // 
            // cartPanel
            // 
            this.cartPanel.Controls.Add(this.btnClearCart);
            this.cartPanel.Controls.Add(this.btnCheckout);
            this.cartPanel.Controls.Add(this.lblTotal);
            this.cartPanel.Controls.Add(this.lblTotalCaption);
            this.cartPanel.Controls.Add(this.lblTaxValue);
            this.cartPanel.Controls.Add(this.lblTaxCaption);
            this.cartPanel.Controls.Add(this.lblSubtotalValue);
            this.cartPanel.Controls.Add(this.lblSubtotalCaption);
            this.cartPanel.Controls.Add(this.lbCart);
            this.cartPanel.Controls.Add(this.lblCartHint);
            this.cartPanel.Controls.Add(this.lblCartTitle);
            this.cartPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cartPanel.Location = new System.Drawing.Point(0, 0);
            this.cartPanel.Margin = new System.Windows.Forms.Padding(0);
            this.cartPanel.Name = "cartPanel";
            this.cartPanel.Size = new System.Drawing.Size(378, 542);
            this.cartPanel.TabIndex = 1;
            // 
            // btnClearCart
            // 
            this.btnClearCart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearCart.Location = new System.Drawing.Point(24, 478);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(330, 34);
            this.btnClearCart.TabIndex = 10;
            this.btnClearCart.Text = "تفريغ السلة";
            this.btnClearCart.UseVisualStyleBackColor = true;
            // 
            // btnCheckout
            // 
            this.btnCheckout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheckout.Location = new System.Drawing.Point(24, 434);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(330, 38);
            this.btnCheckout.TabIndex = 9;
            this.btnCheckout.Text = "إصدار وتأكيد الفاتورة";
            this.btnCheckout.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotal.Location = new System.Drawing.Point(24, 386);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotal.Size = new System.Drawing.Size(196, 34);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "0.00 د.ل";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalCaption.Location = new System.Drawing.Point(226, 394);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalCaption.Size = new System.Drawing.Size(128, 22);
            this.lblTotalCaption.TabIndex = 7;
            this.lblTotalCaption.Text = "الإجمالي النهائي";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTaxValue
            // 
            this.lblTaxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTaxValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTaxValue.Location = new System.Drawing.Point(24, 352);
            this.lblTaxValue.Name = "lblTaxValue";
            this.lblTaxValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTaxValue.Size = new System.Drawing.Size(160, 20);
            this.lblTaxValue.TabIndex = 6;
            this.lblTaxValue.Text = "0.00 د.ل";
            this.lblTaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaxCaption
            // 
            this.lblTaxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTaxCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTaxCaption.Location = new System.Drawing.Point(226, 352);
            this.lblTaxCaption.Name = "lblTaxCaption";
            this.lblTaxCaption.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTaxCaption.Size = new System.Drawing.Size(128, 20);
            this.lblTaxCaption.TabIndex = 5;
            this.lblTaxCaption.Text = "الضريبة";
            this.lblTaxCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtotalValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSubtotalValue.Location = new System.Drawing.Point(24, 324);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubtotalValue.Size = new System.Drawing.Size(160, 20);
            this.lblSubtotalValue.TabIndex = 4;
            this.lblSubtotalValue.Text = "0.00 د.ل";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotalCaption
            // 
            this.lblSubtotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtotalCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtotalCaption.Location = new System.Drawing.Point(226, 324);
            this.lblSubtotalCaption.Name = "lblSubtotalCaption";
            this.lblSubtotalCaption.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSubtotalCaption.Size = new System.Drawing.Size(128, 20);
            this.lblSubtotalCaption.TabIndex = 3;
            this.lblSubtotalCaption.Text = "المجموع الفرعي";
            this.lblSubtotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbCart
            // 
            this.lbCart.FormattingEnabled = true;
            this.lbCart.ItemHeight = 17;
            this.lbCart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbCart.Location = new System.Drawing.Point(24, 90);
            this.lbCart.Name = "lbCart";
            this.lbCart.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbCart.Size = new System.Drawing.Size(330, 208);
            this.lbCart.TabIndex = 2;
            // 
            // lblCartHint
            // 
            this.lblCartHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCartHint.Location = new System.Drawing.Point(24, 52);
            this.lblCartHint.Name = "lblCartHint";
            this.lblCartHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCartHint.Size = new System.Drawing.Size(330, 22);
            this.lblCartHint.TabIndex = 1;
            this.lblCartHint.Text = "أضف المنتجات من الكتالوج لتظهر هنا مع الإجمالي.";
            this.lblCartHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartTitle.Location = new System.Drawing.Point(24, 22);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCartTitle.Size = new System.Drawing.Size(330, 28);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "سلة الطلب";
            this.lblCartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // StoreForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1140, 700);
            this.Controls.Add(this.rootLayout);
            this.MinimumSize = new System.Drawing.Size(1040, 620);
            this.Name = "StoreForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "المتجر ونقطة البيع";
            this.rootLayout.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.bodyLayout.ResumeLayout(false);
            this.catalogPanel.ResumeLayout(false);
            this.catalogPanel.PerformLayout();
            this.cartPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace gym_mangment_system
{
    public partial class StoreForm : Form
    {
        private readonly List<ProductItem> products = new List<ProductItem>();
        private readonly List<ProductItem> cartItems = new List<ProductItem>();

        public StoreForm()
        {
            InitializeComponent();
            ApplyVisualStyles();
            ConfigureFilters();
            SeedProducts();
            RenderProducts();
            RefreshCart();
        }

        private void ApplyVisualStyles()
        {
            UiTheme.ApplyFormStyle(this);
            UiTheme.StyleCard(headerPanel, 24);
            UiTheme.StyleCard(catalogPanel, 24);
            UiTheme.StyleCard(cartPanel, 24);
            UiTheme.StyleTextBox(txtSearch);
            UiTheme.StyleComboBox(cmbCategory);
            UiTheme.StylePrimaryButton(btnCheckout);
            UiTheme.StyleSecondaryButton(btnClearCart);
            UiTheme.StyleListBox(lbCart);

            lblDailySales.BackColor = UiTheme.AccentSoft;
            lblDailySales.ForeColor = UiTheme.Accent;
            lblDailySales.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblTotal.ForeColor = UiTheme.Success;
        }

        private void ConfigureFilters()
        {
            cmbCategory.Items.AddRange(new object[]
            {
                "كل التصنيفات",
                "مكملات",
                "مشروبات",
                "إكسسوارات"
            });
            cmbCategory.SelectedIndex = 0;

            txtSearch.TextChanged += (s, e) => RenderProducts();
            cmbCategory.SelectedIndexChanged += (s, e) => RenderProducts();
            btnClearCart.Click += (s, e) =>
            {
                cartItems.Clear();
                RefreshCart();
            };
            btnCheckout.Click += (s, e) => CheckoutCart();
        }

        private void SeedProducts()
        {
            products.Add(new ProductItem("بروتين واي 2 كجم", "مكملات", 240M));
            products.Add(new ProductItem("كرياتين مونوهيدرات", "مكملات", 95M));
            products.Add(new ProductItem("أحماض أمينية BCAA", "مكملات", 120M));
            products.Add(new ProductItem("مشروب طاقة بدون سكر", "مشروبات", 12M));
            products.Add(new ProductItem("ماء معدني", "مشروبات", 4M));
            products.Add(new ProductItem("حزام رفع", "إكسسوارات", 68M));
            products.Add(new ProductItem("قفازات تدريب", "إكسسوارات", 55M));
            products.Add(new ProductItem("شيكر احترافي", "إكسسوارات", 28M));
        }

        private void RenderProducts()
        {
            string search = txtSearch.Text.Trim();
            string category = cmbCategory.SelectedItem == null ? "كل التصنيفات" : cmbCategory.SelectedItem.ToString();

            IEnumerable<ProductItem> filteredProducts = products.Where(product =>
                (category == "كل التصنيفات" || product.Category == category) &&
                (string.IsNullOrWhiteSpace(search) || product.Name.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0));

            pnlProducts.SuspendLayout();
            pnlProducts.Controls.Clear();

            foreach (ProductItem product in filteredProducts)
            {
                pnlProducts.Controls.Add(CreateProductCard(product));
            }

            pnlProducts.ResumeLayout();
            lblDailySales.Text = string.Format("مبيعات اليوم: {0:0.00} د.ل", cartItems.Sum(item => item.Price));
        }

        private Control CreateProductCard(ProductItem product)
        {
            Panel card = new Panel();
            card.Size = new Size(198, 122);
            card.Margin = new Padding(0, 0, 12, 12);
            card.RightToLeft = RightToLeft.Yes;
            UiTheme.StyleCard(card, 16);

            Label nameLabel = new Label();
            nameLabel.Text = product.Name;
            nameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            nameLabel.Location = new Point(14, 14);
            nameLabel.Size = new Size(170, 44);
            nameLabel.TextAlign = ContentAlignment.TopRight;

            Label categoryLabel = new Label();
            categoryLabel.Text = product.Category;
            categoryLabel.ForeColor = UiTheme.TextSecondary;
            categoryLabel.Location = new Point(14, 62);
            categoryLabel.Size = new Size(170, 20);
            categoryLabel.TextAlign = ContentAlignment.MiddleRight;

            Label priceLabel = new Label();
            priceLabel.Text = string.Format("{0:0.00} د.ل", product.Price);
            priceLabel.ForeColor = UiTheme.Accent;
            priceLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            priceLabel.Location = new Point(14, 88);
            priceLabel.Size = new Size(80, 22);
            priceLabel.TextAlign = ContentAlignment.MiddleLeft;

            Button addButton = new Button();
            addButton.Text = "إضافة";
            addButton.Size = new Size(84, 30);
            addButton.Location = new Point(100, 84);
            addButton.Tag = product;
            UiTheme.StylePrimaryButton(addButton);
            addButton.Click += (s, e) => AddToCart((ProductItem)addButton.Tag);

            card.Controls.Add(nameLabel);
            card.Controls.Add(categoryLabel);
            card.Controls.Add(priceLabel);
            card.Controls.Add(addButton);
            return card;
        }

        private void AddToCart(ProductItem product)
        {
            cartItems.Add(product);
            RefreshCart();
            lblDailySales.Text = string.Format("مبيعات اليوم: {0:0.00} د.ل", cartItems.Sum(item => item.Price));
        }

        private void RefreshCart()
        {
            lbCart.Items.Clear();

            foreach (ProductItem item in cartItems)
            {
                lbCart.Items.Add(string.Format("{0}  -  {1:0.00} د.ل", item.Name, item.Price));
            }

            if (lbCart.Items.Count == 0)
            {
                lbCart.Items.Add("لم تتم إضافة أي منتج بعد.");
            }

            decimal subtotal = cartItems.Sum(item => item.Price);
            decimal tax = subtotal * 0.15M;
            decimal total = subtotal + tax;

            lblSubtotalValue.Text = string.Format("{0:0.00} د.ل", subtotal);
            lblTaxValue.Text = string.Format("{0:0.00} د.ل", tax);
            lblTotal.Text = string.Format("{0:0.00} د.ل", total);
            btnCheckout.Enabled = cartItems.Count > 0;
        }

        private void CheckoutCart()
        {
            decimal total = cartItems.Sum(item => item.Price) * 1.15M;
            MessageBox.Show(string.Format("تم تجهيز الفاتورة بقيمة {0:0.00} د.ل.", total), "إصدار فاتورة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private sealed class ProductItem
        {
            public ProductItem(string name, string category, decimal price)
            {
                Name = name;
                Category = category;
                Price = price;
            }

            public string Name { get; private set; }

            public string Category { get; private set; }

            public decimal Price { get; private set; }
        }
    }
}

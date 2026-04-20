using System;
using System.Windows.Forms;

namespace gym_mangment_system
{
    public partial class DietPlanForm : Form
    {
        public DietPlanForm()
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
            UiTheme.StyleCard(ingredientsPanel, 24);
            UiTheme.StyleCard(editorPanel, 24);
            UiTheme.StyleTextBox(txtClient);
            UiTheme.StyleComboBox(cmbGoal);
            UiTheme.StyleTextBox(txtFood);
            UiTheme.StyleTextBox(txtComments);
            UiTheme.StylePrimaryButton(btnSavePlan);
            UiTheme.StyleSecondaryButton(btnWhatsApp);
            UiTheme.StyleListBox(listIng);
            UiTheme.StyleListBox(listHistory);
        }

        private void SeedForm()
        {
            cmbGoal.Items.AddRange(new object[]
            {
                "زيادة الكتلة العضلية",
                "خفض نسبة الدهون",
                "المحافظة على الوزن"
            });
            cmbGoal.SelectedIndex = 0;

            txtClient.Text = "محمد سالم";
            txtFood.Text = "وجبة 1: شوفان + حليب خالي الدسم + موز" + Environment.NewLine +
                "وجبة 2: صدور دجاج + أرز بني + بروكلي" + Environment.NewLine +
                "وجبة 3: زبادي يوناني + لوز";
            txtComments.Text = "التركيز على توزيع البروتين خلال اليوم مع شرب 2.5 لتر ماء وتقليل السكريات البسيطة.";

            listHistory.Items.Add("تم إرسال خطة سارة علي عبر WhatsApp");
            listHistory.Items.Add("تم حفظ خطة أحمد محمد");
            listHistory.Items.Add("تم تعديل خطة خالد إبراهيم");
        }

        private void BindEvents()
        {
            listIng.SelectedIndexChanged += (s, e) =>
            {
                if (listIng.SelectedItem == null)
                {
                    return;
                }

                string ingredient = listIng.SelectedItem.ToString();
                if (!txtFood.Text.Contains(ingredient))
                {
                    if (!string.IsNullOrWhiteSpace(txtFood.Text))
                    {
                        txtFood.AppendText(Environment.NewLine);
                    }

                    txtFood.AppendText("- " + ingredient);
                }
            };

            btnSavePlan.Click += (s, e) =>
            {
                listHistory.Items.Insert(0, string.Format("تم حفظ خطة {0} بتاريخ {1:HH:mm}", txtClient.Text.Trim(), DateTime.Now));
                MessageBox.Show("تم حفظ الخطة الغذائية بنجاح.", "حفظ الخطة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
        }

        private void BtnWhatsApp_Click(object sender, EventArgs e)
        {
            listHistory.Items.Insert(0, string.Format("تم إرسال خطة {0} عبر WhatsApp", txtClient.Text.Trim()));
            MessageBox.Show("تم إرسال الخطة بنجاح عبر WhatsApp.", "إرسال الخطة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

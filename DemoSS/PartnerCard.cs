using System;
using System.Windows.Forms;
using DemoSS.Models;

namespace DemoSS
{
    public partial class PartnerCard : UserControl
    {
        private Partners _partner;
        public PartnerCard()
        {
            InitializeComponent();  
        }

        public void SetData(Partners partner)
        {
            _partner = partner;
            lblTitle.Text = partner.Type + " | " + partner.Name;

            // Рассчитываем скидку на основе TotalSpent
            int discount = CalculateDiscount(partner.TotalSpent);
            lblPercent.Text = discount + "%";

            lblDirector.Text = partner.Director;
            lblPhone.Text = partner.Phone;
            lblRating.Text = "Рейтинг: " + partner.Rating;
        }
        public void PartnerCard_Click(object sender, EventArgs e)
        {
            using (var editForm = new PartnerEditForm(_partner))
            {
                editForm.ShowDialog();
                var form = ParentForm as MainForm;
                form!.LoadPartners();
            }
        }

        public static int CalculateDiscount(decimal totalSpent)
        {
            if (totalSpent >= 100000)
                return 20;
            else if (totalSpent >= 50000)
                return 15;
            else if (totalSpent >= 25000)
                return 10;
            else if (totalSpent >= 10000)
                return 5;
            else
                return 0;
        }
    }
}
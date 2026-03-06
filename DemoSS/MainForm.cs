using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using DemoSS.Models;

namespace DemoSS
{
    public partial class MainForm : Form
    {
        private readonly Connect db = new Connect();

        public MainForm()
        {
            InitializeComponent();
            db.Database.EnsureCreated();

            LoadPartners();
        }

        // Button1 - Партнеры на FlowLayoutPanel

        public void LoadPartners()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Visible = true;
            dataGridView1.Visible = false;

            var partners = db.Partners.ToList();

            foreach (var partner in partners)
            {
                var card = new PartnerCard();
                card.SetData(partner);
                flowLayoutPanel1.Controls.Add(card);
            }
        }
        private void buttonPartner_Click(object sender, EventArgs e)
        {
            LoadPartners();
            RecalculatePartnersTotalSpent();
        }
        private void RecalculatePartnersTotalSpent()
        {
            try
            {
                var partners = db.Partners.ToList();

                foreach (var partner in partners)
                {
                    // Загружаем данные в память и считаем сумму в C#
                    var orderLines = db.Requests
                        .Where(r => r.PartnerId == partner.Id)
                        .Join(db.Products,
                            r => r.ProductId,
                            p => p.Id,
                            (r, p) => new { Price = p.Price, Quantity = r.Quantity })
                        .ToList();

                    decimal total = orderLines.Sum(x => x.Price * x.Quantity);

                    partner.TotalSpent = total;
                    partner.Discount = PartnerCard.CalculateDiscount(total);
                }

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка пересчёта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddPartner_Click(object sender, EventArgs e)
        {
            using (var form = new AddPartnerForm(db))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPartners(); // Обновляем список
                }
            }
        }
        // Button4 - Заявки
        private void buttonHirtory_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Visible = false;
            dataGridView1.Visible = true;

            // Загружаем справочники в память
            var managers = db.Managers.ToList();
            var partners = db.Partners.ToList();
            var products = db.Products.ToList();

            // JOIN вручную через LINQ
            var requestsWithNames = db.Requests
                .AsEnumerable() // Переключаем на клиентскую сторону
                .Select(r => new
                {
                    r.Id,
                    // Подтягиваем имя менеджера по ManagerId
                    Менеджер = managers
                        .Where(m => m.Id == r.ManagerId)
                        .Select(m => m.LastName + " " + m.FirstName)
                        .FirstOrDefault() ?? "Неизвестно",

                    // Подтягиваем название партнёра по PartnerId
                    Партнёр = partners
                        .Where(p => p.Id == r.PartnerId)
                        .Select(p => p.Name)
                        .FirstOrDefault() ?? "Неизвестно",

                    // Подтягиваем название продукта по ProductId
                    Продукт = products
                        .Where(p => p.Id == r.ProductId)
                        .Select(p => p.Name)
                        .FirstOrDefault() ?? "Неизвестно",

                    Количество = r.Quantity,

                    // Считаем сумму заказа
                    Сумма = (products
                        .Where(p => p.Id == r.ProductId)
                        .Select(p => p.Price)
                        .FirstOrDefault()) * r.Quantity,

                    Дата = r.Date
                })
                .ToList();

            dataGridView1.DataSource = requestsWithNames;
        }
    }
}
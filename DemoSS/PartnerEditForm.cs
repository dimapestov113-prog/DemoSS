using System;
using System.Linq;
using System.Windows.Forms;
using DemoSS.Models;

namespace DemoSS
{
    public partial class PartnerEditForm : Form
    {
        private readonly Partners _partner;

        public PartnerEditForm(Partners partner)
        {
            InitializeComponent();
            _partner = partner;
            LoadPartnerData();
        }

        private void LoadPartnerData()
        {
            // Показываем имя партнёра в заголовке
            lblTitle.Text = $"Редактирование: {_partner.Name}";

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            // Добавляем колонки
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Column",
                HeaderText = "Поле"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "Значение",
            });

            // Заполняем данными
            dataGridView1.Rows.Add("Название", _partner.Name);
            dataGridView1.Rows.Add("Тип", _partner.Type);
            dataGridView1.Rows.Add("Директор", _partner.Director);
            dataGridView1.Rows.Add("Телефон", _partner.Phone);
            dataGridView1.Rows.Add("Рейтинг", _partner.Rating.ToString());
            dataGridView1.Rows.Add("Всего потрачено", _partner.TotalSpent.ToString());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                _partner.Name = dataGridView1.Rows[0].Cells[1].Value?.ToString();
                _partner.Type = dataGridView1.Rows[1].Cells[1].Value?.ToString();
                _partner.Director = dataGridView1.Rows[2].Cells[1].Value?.ToString();
                _partner.Phone = dataGridView1.Rows[3].Cells[1].Value?.ToString();
                _partner.Rating = int.Parse(dataGridView1.Rows[4].Cells[1].Value?.ToString() ?? "0");
                _partner.TotalSpent = decimal.Parse(dataGridView1.Rows[5].Cells[1].Value?.ToString() ?? "0");

                _partner.Discount = PartnerCard.CalculateDiscount(_partner.TotalSpent);

                using (var db = new Connect())
                {
                    db.Partners.Update(_partner);
                    db.SaveChanges();
                }
                Close();
                //MainForm.LoadPartners(); не хочет((
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Вы действительно хотите удалить партнера \"{_partner.Name}\"?\n\n" +
                "Все связанные заявки также будут удалены!",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new Connect())
                    {
                        // Сначала удаляем связанные заявки
                        var requests = db.Requests.Where(r => r.PartnerId == _partner.Id).ToList();
                        db.Requests.RemoveRange(requests);

                        // Затем удаляем партнера
                        db.Partners.Remove(_partner);
                        db.SaveChanges();
                    }

                    MessageBox.Show("Партнер успешно удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //Я БАЛБЕС ДОБАВИЛ ЭТУ Х 3 РАЗА ВО ВСЕ ФОРМЫ ГДЕ ИДЕТ эта штука
        //private int CalculateDiscount(decimal totalSpent)
        //{
        //    if (totalSpent >= 100000) return 20;
        //    else if (totalSpent >= 50000) return 15;
        //    else if (totalSpent >= 25000) return 10;
        //    else if (totalSpent >= 10000) return 5;
        //    else return 0;
        //}
    }
}
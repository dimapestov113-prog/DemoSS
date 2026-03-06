using System;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;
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
            // Заголовок
            lblTitle.Text = $"Редактирование: {_partner.Name}";

            // Заполняем поля данными из базы
            textBoxName.Text = _partner.Name;
            comboBoxType.Text = _partner.Type;
            textBoxDirector.Text = _partner.Director;
            textBoxPhone.Text = FormatPhone(_partner.Phone);
        }

        private void TextBoxLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем буквы, пробел и управляющие символы
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TextBoxPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Только цифры и управляющие символы
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TextBoxPhone_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            int cursorPos = tb.SelectionStart;
            int textLen = tb.Text.Length;

            // Только цифры
            string digits = GetOnlyDigits(tb.Text);

            // Максимум 10 цифр
            if (digits.Length > 10)
                digits = digits.Substring(0, 10);

            // Форматируем
            string formatted = FormatPhone(digits);

            if (tb.Text != formatted)
            {
                tb.Text = formatted;
                int newCursorPos = cursorPos + (tb.Text.Length - textLen);
                tb.SelectionStart = Math.Max(0, Math.Min(newCursorPos, tb.Text.Length));
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация Name
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return;
            }
            if (!Regex.IsMatch(textBoxName.Text, @"^[А-Яа-яA-Za-z\s]+$"))
            {
                MessageBox.Show("Название должно содержать только буквы!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return;
            }

            // Валидация Type
            if (string.IsNullOrWhiteSpace(comboBoxType.Text))
            {
                MessageBox.Show("Выберите тип!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxType.Focus();
                return;
            }

            // Валидация Director
            if (string.IsNullOrWhiteSpace(textBoxDirector.Text))
            {
                MessageBox.Show("Введите имя директора!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDirector.Focus();
                return;
            }
            if (!Regex.IsMatch(textBoxDirector.Text, @"^[А-Яа-яA-Za-z\s]+$"))
            {
                MessageBox.Show("Имя директора должно содержать только буквы!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDirector.Focus();
                return;
            }

            // Валидация Phone
            if (string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show("Введите номер телефона!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPhone.Focus();
                return;
            }

            string phoneDigits = GetOnlyDigits(textBoxPhone.Text);
            if (phoneDigits.Length != 10)
            {
                MessageBox.Show("Номер телефона должен содержать 10 цифр (XXX XXX XX XX)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPhone.Focus();
                return;
            }

            // Сохранение
            try
            {
                _partner.Name = textBoxName.Text.Trim();
                _partner.Type = comboBoxType.Text.Trim();
                _partner.Director = textBoxDirector.Text.Trim();
                _partner.Phone = phoneDigits;
                _partner.Discount = PartnerCard.CalculateDiscount(_partner.TotalSpent);

                using (var db = new Connect())
                {
                    db.Partners.Update(_partner);
                    db.SaveChanges();
                }

                this.DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Удалить партнера \"{_partner.Name}\"?\nВсе заявки будут удалены!",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new Connect())
                    {
                        var requests = db.Requests.Where(r => r.PartnerId == _partner.Id).ToList();
                        db.Requests.RemoveRange(requests);
                        db.Partners.Remove(_partner);
                        db.SaveChanges();
                    }

                    MessageBox.Show("Партнер успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string FormatPhone(string digits)
        {
            if (string.IsNullOrEmpty(digits))
                return "";

            digits = GetOnlyDigits(digits);

            if (digits.Length != 10)
                return digits;

            return $"{digits.Substring(0, 3)} {digits.Substring(3, 3)} {digits.Substring(6, 2)} {digits.Substring(8, 2)}";
        }

        // Только цифры из строки
        private string GetOnlyDigits(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            return new string(text.Where(char.IsDigit).ToArray());
        }
    }
}
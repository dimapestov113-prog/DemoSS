using DemoSS.Models;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DemoSS
{
    public partial class AddPartnerForm : Form
    {
        private readonly Connect db;

        public AddPartnerForm(Connect context)
        {
            InitializeComponent();
            db = context;
            this.Text = "Добавление партнёра";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // Валидация Name
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название партнёра!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Выберите тип партнёра!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            string phoneDigits = new string(textBoxPhone.Text.Where(char.IsDigit).ToArray());
            if (phoneDigits.Length != 10)
            {
                MessageBox.Show("Номер телефона должен содержать 10 цифр (формат: XXX XXX XX XX)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPhone.Focus();
                return;
            }

            // Сохранение
            try
            {
                var partner = new Partners
                {
                    Name = textBoxName.Text.Trim(),
                    Type = comboBoxType.Text.Trim(),
                    Director = textBoxDirector.Text.Trim(),
                    Phone = textBoxPhone.Text, // Сохраняем с форматированием
                    Rating = 0,
                    TotalSpent = 0,
                    Discount = 0
                };

                db.Partners.Add(partner);
                db.SaveChanges();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textBoxPhone_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb == null) return;

            int cursorPos = tb.SelectionStart;
            int textLength = tb.Text.Length;

            // Оставляем только цифры
            string digits = new string(tb.Text.Where(char.IsDigit).ToArray());

            // Ограничиваем 10 цифрами
            if (digits.Length > 10)
                digits = digits.Substring(0, 10);

            // Форматируем: XXX XXX XX XX
            string formatted = FormatPhone(digits);

            if (tb.Text != formatted)
            {
                tb.Text = formatted;
                tb.SelectionStart = Math.Min(cursorPos + (tb.Text.Length - textLength), tb.Text.Length);
            }
        }

        private string FormatPhone(string digits)
        {
            if (string.IsNullOrEmpty(digits)) return "";

            string result = "";
            int i = 0;

            // Первые 3 цифры
            if (i < digits.Length) result += digits.Substring(i, Math.Min(3, digits.Length - i));
            i += 3;

            // Пробел + следующие 3 цифры
            if (i < digits.Length)
            {
                result += " " + digits.Substring(i, Math.Min(3, digits.Length - i));
                i += 3;
            }

            // Пробел + следующие 2 цифры
            if (i < digits.Length)
            {
                result += " " + digits.Substring(i, Math.Min(2, digits.Length - i));
                i += 2;
            }

            // Пробел + последние 2 цифры
            if (i < digits.Length)
            {
                result += " " + digits.Substring(i, Math.Min(2, digits.Length - i));
            }

            return result;
        }

        private void textBoxPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры и управляющие символы
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void textBoxName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем буквы, пробел и управляющие символы
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBoxDirector_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void comboBoxType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NET_LAB_6_BITS_241_Zaritskaya
{
    public partial class Form1 : Form
    {
        private IPersonManager _personManager;

        public Form1()
        {
            InitializeComponent();
            _personManager = new PersonManager();
            UpdatePeopleList();
            UpdateStatistics();
        }

        private void UpdatePeopleList()
        {
            listBoxPeople.Items.Clear();
            var people = _personManager.GetAllPeople();
            foreach (var person in people)
            {
                listBoxPeople.Items.Add(person);
            }
        }

        private void UpdateStatistics()
        {
            lblTotalCount.Text = _personManager.GetTotalCount().ToString();
            lblAverageAge.Text = _personManager.GetAverageAge().ToString("F1");

            var oldest = _personManager.GetOldestPerson();
            lblOldest.Text = oldest != null ? oldest.ToString() : "Нет данных";

            var youngest = _personManager.GetYoungestPerson();
            lblYoungest.Text = youngest != null ? youngest.ToString() : "Нет данных";
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtAge.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtAge.Text, out int age) || age < 0 || age > 150)
                {
                    MessageBox.Show("Введите корректный возраст!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var person = new Person(
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    age,
                    txtEmail.Text.Trim()
                );

                _personManager.AddPerson(person);
                UpdatePeopleList();
                UpdateStatistics();

                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();
                txtEmail.Clear();

                MessageBox.Show("Человек успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (listBoxPeople.SelectedItem is Person selectedPerson)
            {
                _personManager.RemovePerson(selectedPerson);
                UpdatePeopleList();
                UpdateStatistics();
                MessageBox.Show("Человек удален из коллекции!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Выберите человека для удаления!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите очистить всю коллекцию?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _personManager.ClearAll();
                UpdatePeopleList();
                UpdateStatistics();
                MessageBox.Show("Коллекция очищена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnFindByAge_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSearchAge.Text, out int age))
            {
                var result = _personManager.FindByAge(age);
                ShowSearchResult(result, $"Люди возрастом {age} лет:");
            }
            else
            {
                MessageBox.Show("Введите корректный возраст!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnFindByLastName_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSearchLastName.Text))
            {
                var result = _personManager.FindByLastName(txtSearchLastName.Text.Trim());
                ShowSearchResult(result, $"Люди с фамилией {txtSearchLastName.Text}:");
            }
            else
            {
                MessageBox.Show("Введите фамилию для поиска!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnFindByAgeRange_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMinAge.Text, out int minAge) &&
                int.TryParse(txtMaxAge.Text, out int maxAge))
            {
                var result = _personManager.FindByAgeRange(minAge, maxAge);
                ShowSearchResult(result, $"Люди в возрасте от {minAge} до {maxAge} лет:");
            }
            else
            {
                MessageBox.Show("Введите корректный диапазон возрастов!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowSearchResult(List<Person> result, string title)
        {
            if (result.Count == 0)
            {
                MessageBox.Show("Ничего не найдено!", "Результат поиска",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string message = title + "\n\n";
            foreach (var person in result)
            {
                message += $"{person}\n";
            }

            MessageBox.Show(message, "Результат поиска",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSortLastName_Click(object sender, EventArgs e)
        {
            _personManager.SortByLastName();
            UpdatePeopleList();
        }

        private void btnSortAge_Click(object sender, EventArgs e)
        {
            _personManager.SortByAge();
            UpdatePeopleList();
        }

        private void btnSortFirstName_Click(object sender, EventArgs e)
        {
            _personManager.SortByFirstName();
            UpdatePeopleList();
        }

        private void btnUpdateEmail_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNewEmail.Text))
            {
                var parts = txtNewEmail.Text.Split(' ');
                if (parts.Length >= 2)
                {
                    string firstName = parts[0];
                    string lastName = parts[1];
                    string newEmail = parts.Length > 2 ? parts[2] : "default@mail.ru";

                    _personManager.UpdatePersonEmail(firstName, lastName, newEmail);
                    UpdatePeopleList();
                    UpdateStatistics();

                    MessageBox.Show("Email обновлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Введите в формате: Имя Фамилия НовыйEmail", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}

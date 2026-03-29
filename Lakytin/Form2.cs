using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lakytin
{
    public partial class Form2 : Form
    {
        // Строка подключения (вынесена в общую переменную)
        string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-25; password=ISPr25-25; database=ISPr25-25_KazadaevNV_library_db; Sslmode=none";

        public Form2()
        {
            InitializeComponent();
            LoadData(); // Сразу при открытии загружаем данные из БД
        }

        private void LoadData() // Метод для обновления таблицы на экране
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM book"; // Запрос на получение всех книг
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection); // "Перевозчик" данных
                    DataTable dataTable = new DataTable(); // Таблица в памяти
                    adapter.Fill(dataTable); // Переносим данные из БД в таблицу в памяти
                    dataGridView1.DataSource = dataTable; // Привязываем таблицу к сетке на форме
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0) // Если пользователь выбрал строку
            {
                // Узнаем индекс (номер) выделенной строки
                int selectedRowIndex = dataGridView1.SelectedRows[0].Index;
                // Достаем ID книги из ячейки "idbook" этой строки
                int bookId = Convert.ToInt32(dataGridView1.Rows[selectedRowIndex].Cells["idbook"].Value);

                // Спрашиваем подтверждение
                var confirmResult = MessageBox.Show("Вы уверены?", "Удаление", MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    using (MySqlConnection connection = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            connection.Open();
                            string query = "DELETE FROM book WHERE idbook = @idbook"; // Запрос на удаление
                            MySqlCommand command = new MySqlCommand(query, connection);
                            command.Parameters.AddWithValue("@idbook", bookId); // Подставляем ID
                            command.ExecuteNonQuery(); // Выполняем команду удаления

                            LoadData(); // Обновляем список, чтобы книга исчезла
                            MessageBox.Show("Книга удалена.");
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add mainForm = new Add(); // Создаем экземпляр главной формы
            mainForm.Show(); // Показываем главную форму
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Edit mainForm = new Edit(); // Создаем экземпляр главной формы
            mainForm.Show(); // Показываем главную форму
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();

            // Показываем её
            f1.Show();

            // Закрываем текущую форму
            this.Close();
        }
    }
}

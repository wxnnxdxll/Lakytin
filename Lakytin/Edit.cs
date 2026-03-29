using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lakytin
{
    public partial class Edit : Form
    {
        private int bookId; // Переменная "в уме", чтобы помнить, какую книгу правим
        string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-25; password=ISPr25-25; database=ISPr25-25_KazadaevNV_library_db; Sslmode=none";

        public Edit()
        {
            InitializeComponent();
        }

        // Конструктор, который ПРИНИМАЕТ данные из главной формы
        public Edit(int id, string name, string author, decimal price)
        {
            InitializeComponent();
            bookId = id; // Сохраняем ID
            textBox1.Text = name; // Заполняем поле старым названием
            textBox2.Text = author; // Заполняем поле старым автором
            textBox3.Text = price.ToString(); // Заполняем поле старой ценой
        }

        private void Edit_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Запрос на обновление существующей книги по её ID
                    string query = "UPDATE book SET name = @name, author_id = @author, cena = @price WHERE idbook = @idbook";
                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", textBox1.Text);
                    command.Parameters.AddWithValue("@author", textBox2.Text);
                    command.Parameters.AddWithValue("@price", Convert.ToDecimal(textBox3.Text));
                    command.Parameters.AddWithValue("@idbook", bookId); // Используем наш ID

                    command.ExecuteNonQuery(); // Отправляем изменения в базу
                    MessageBox.Show("Запись успешно обновлена.");
                    this.Close(); // Закрываем форму
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

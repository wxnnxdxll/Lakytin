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
using System.Xml.Linq;

namespace Lakytin
{
    public partial class Add : Form
    {
        string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-25; password=ISPr25-25; database=ISPr25-25_KazadaevNV_library_db; Sslmode=none";
        public Add()
        {
            InitializeComponent();
            LoadAuthors(); // Загружаем список авторов в ComboBox
        }

        private void LoadAuthors() // Метод для выпадающего списка
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT idauthor, author_name FROM author ORDER BY author_name";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbAuthor.DataSource = dt; // Источник данных для списка
                cbAuthor.DisplayMember = "author_name"; // Что видит пользователь (имя)
                cbAuthor.ValueMember = "idauthor"; // Что реально сохраняем (ID)
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                decimal price; // Проверяем, введена ли корректная цена
                if (!decimal.TryParse(tbPrice.Text, out price)) { MessageBox.Show("Ошибка цены"); return; }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Запрос на вставку новой записи
                    string sql = "INSERT INTO book (name, author_id, cena) VALUES (@name, @author_id, @cena)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", tbName.Text.Trim()); // Название
                    cmd.Parameters.AddWithValue("@author_id", cbAuthor.SelectedValue); // Выбранный ID автора
                    cmd.Parameters.AddWithValue("@cena", price); // Цена

                    cmd.ExecuteNonQuery(); // Выполняем сохранение
                    this.Close(); // Закрываем окно
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

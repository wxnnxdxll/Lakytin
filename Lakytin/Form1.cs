using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Lakytin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string login = textBox1.Text; // Берем текст из поля логина
            string password = textBox2.Text; // Берем текст из поля пароля

            // Проверяем: если логин или пароль пустые (или только пробелы)
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!"); // Показываем предупреждение
                return; // Останавливаем выполнение кода
            }

            // Создаем строку подключения к серверу БД
            string connStr = "server=cfif31.ru; port=3306; username=ISPr25-25; password=ISPr25-25; database=ISPr25-25_KazadaevNV_library_db; Sslmode=none";

            // Используем 'using', чтобы соединение закрылось само после работы
            using (var connection = new MySqlConnection(connStr))
            {
                try // Блок для обработки ошибок (если сервер недоступен)
                {
                    connection.Open(); // Открываем соединение с базой данных

                    // Запрос: считаем количество строк, где логин и пароль совпадают
                    string query = "SELECT COUNT(*) FROM librarian WHERE login = @login AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Безопасно подставляем логин и пароль (защита от взлома)
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        // Выполняем запрос и получаем одно число (результат COUNT)
                        int result = Convert.ToInt32(cmd.ExecuteScalar());

                        if (result > 0) // Если найдено больше 0 строк (пользователь есть)
                        {
                            MessageBox.Show("Успешный вход!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Form2 mainForm = new Form2(); // Создаем экземпляр главной формы
                            mainForm.Show(); // Показываем главную форму
                            this.Hide(); // Прячем текущее окно логина
                        }
                        else // Если результат 0 (неверные данные)
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex) // Если произошла ошибка (например, нет интернета)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Критическая ошибка");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RegisterForm mainForm = new RegisterForm(); // Создаем экземпляр главной формы
            mainForm.Show(); // Показываем главную форму
        }
    }
}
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
    public partial class RegisterForm : Form
    {
        string connectionString = "server=cfif31.ru; port=3306; username=ISPr25-25; password=ISPr25-25; database=ISPr25-25_KazadaevNV_library_db; Sslmode=none";
  
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string pass = textBox2.Text;

            // 1. Проверяем, не пустые ли поля
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // 2. Сначала проверяем, нет ли уже такого логина в базе
                    string checkQuery = "SELECT COUNT(*) FROM librarian WHERE login = @login";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@login", login);

                    int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (userExists > 0)
                    {
                        MessageBox.Show("Этот логин уже занят, выберите другой.");
                        return;
                    }

                    // 3. Если логин свободен, записываем нового пользователя
                    string insertQuery = "INSERT INTO librarian (login, password) VALUES (@login, @password)";
                    MySqlCommand insertCmd = new MySqlCommand(insertQuery, connection);
                    insertCmd.Parameters.AddWithValue("@login", login);
                    insertCmd.Parameters.AddWithValue("@password", pass); // В идеале пароль нужно хешировать

                    if (insertCmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Регистрация прошла успешно!");
                        // Возвращаемся на форму входа
                        Form1 loginForm = new Form1();
                        loginForm.Show();
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при регистрации: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();

        }
    }
}

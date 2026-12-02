using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DANILKA_RUDIK_DANILAKA
{
    public partial class Form1 : Form
    {
        string connString = "server=localhost;user=root;password=root;database=dobrota;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // пусто — но метод существует, ошибка дизайнера уйдёт
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (login == "" || password == "")
            {
                MessageBox.Show("Введи логин и пароль!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT user_id, is_admin, is_blocked FROM user WHERE login = @login AND passwodl = @password";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        bool isBlocked = Convert.ToBoolean(reader["is_blocked"]);
                        if (isBlocked)
                        {
                            MessageBox.Show("Аккаунт заблокирован!");
                            return;
                        }

                        bool isAdmin = Convert.ToBoolean(reader["is_admin"]);
                        MessageBox.Show("Вход выполнен! Админ: " + isAdmin);

                        Form2 frm = new Form2();
                        frm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
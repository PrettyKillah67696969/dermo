using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DANILKA_RUDIK_DANILAKA
{
    public partial class Form1 : Form
    {
        private const string ConnectionString = "server=localhost;user=root;password=root;database=dobrota;";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введи логин и пароль.");
                return;
            }

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                using var command = new MySqlCommand(
                    "SELECT user_id, is_admin, is_blocked FROM user WHERE login = @login AND passwodl = @password",
                    connection);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);

                using var reader = command.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show("Неверный логин или пароль.");
                    return;
                }

                if (Convert.ToBoolean(reader["is_blocked"]))
                {
                    MessageBox.Show("Аккаунт заблокирован.");
                    return;
                }

                bool isAdmin = Convert.ToBoolean(reader["is_admin"]);
                reader.Close();

                MessageBox.Show(isAdmin ? "Вход выполнен, роль: администратор." : "Вход выполнен.");

                var form = new Form2();
                form.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
            }
        }
    }
}

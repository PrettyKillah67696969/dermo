using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DANILKA_RUDIK_DANILAKA
{
    public partial class Form2 : Form
    {
        string connString = "server=localhost;user=root;password=root;database=dobrota;";

        public Form2()
        {
            InitializeComponent();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT todo_id, name, text, created_at FROM to_do";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Пробегаемся по строкам и ставим номера по порядку (1, 2, 3...)
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        dataGridView1.Rows[i].Cells["todo_id"].Value = (i + 1).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        // aDD
        private void buttonadd_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "INSERT INTO to_do (name, text, created_at, User_idUser) VALUES (@name, @text, NOW(), 1)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", "Новая задача");
                    cmd.Parameters.AddWithValue("@text", "Описание задачи");
                    cmd.ExecuteNonQuery();

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        // Deleted
        private void buttonDeleted_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выбери строку для удаления!");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["todo_id"].Value);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "DELETE FROM to_do WHERE todo_id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        // Change
        private void buttonchange_Click(object sender, EventArgs e)
        {
            //  проверка заполнения
            if (dataGridView1.DataSource == null)
            {
                MessageBox.Show("Таблица пуста!");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    DataTable dt = (DataTable)dataGridView1.DataSource;
                    MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT todo_id, name, text, created_at FROM to_do", conn);
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                    adapter.Update(dt);
                    MessageBox.Show("Изменения сохранены в базе!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message);
            }
        }
        // Save
        private void buttonsave_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT todo_id, name, text, created_at FROM to_do", conn);
                    MySqlCommandBuilder builder = new MySqlCommandBuilder(adapter);
                    DataTable dt = (DataTable)dataGridView1.DataSource;
                    adapter.Update(dt);

                    MessageBox.Show("Сохранено!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}
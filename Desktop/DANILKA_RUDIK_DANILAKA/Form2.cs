using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DANILKA_RUDIK_DANILAKA
{
    public partial class Form2 : Form
    {
        private const string ConnectionString = "server=localhost;user=root;password=root;database=dobrota;";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            dataGridView1.Rows[e.RowIndex].HeaderCell.Value = (e.RowIndex + 1).ToString();
        }

        private void LoadData()
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                using var adapter = new MySqlDataAdapter(
                    "SELECT todo_id, name, text, created_at FROM to_do ORDER BY todo_id", connection);

                var table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;
                ConfigureColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void ConfigureColumns()
        {
            if (dataGridView1.Columns["todo_id"] is { } idColumn)
            {
                idColumn.Visible = false;
            }

            if (dataGridView1.Columns["name"] is { } nameColumn)
            {
                nameColumn.HeaderText = "Название";
            }

            if (dataGridView1.Columns["text"] is { } textColumn)
            {
                textColumn.HeaderText = "Описание";
                textColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dataGridView1.Columns["created_at"] is { } createdColumn)
            {
                createdColumn.HeaderText = "Создана";
                createdColumn.ReadOnly = true;
            }
        }

        private int? SelectedId()
        {
            return dataGridView1.CurrentRow?.DataBoundItem is DataRowView view
                ? Convert.ToInt32(view.Row["todo_id"])
                : null;
        }

        private static bool TryReadRow(DataGridViewRow row, out string name, out string text)
        {
            name = Convert.ToString(row.Cells["name"].Value)?.Trim() ?? "";
            text = Convert.ToString(row.Cells["text"].Value)?.Trim() ?? "";

            if (name.Length == 0)
            {
                MessageBox.Show("Название не может быть пустым.");
                return false;
            }

            return true;
        }

        private void buttonadd_Click(object sender, EventArgs e)
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                using var command = new MySqlCommand(
                    "INSERT INTO to_do (name, text, created_at, User_idUser) VALUES (@name, @text, NOW(), 1)",
                    connection);
                command.Parameters.AddWithValue("@name", "Новая задача");
                command.Parameters.AddWithValue("@text", "");
                command.ExecuteNonQuery();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void buttonDeleted_Click(object sender, EventArgs e)
        {
            if (SelectedId() is not int id)
            {
                MessageBox.Show("Выбери строку для удаления.");
                return;
            }

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                using var command = new MySqlCommand("DELETE FROM to_do WHERE todo_id = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        private void buttonchange_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow is not { } row || SelectedId() is not int id)
            {
                MessageBox.Show("Выбери строку.");
                return;
            }

            dataGridView1.EndEdit();

            if (!TryReadRow(row, out string name, out string text))
            {
                return;
            }

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                using var command = new MySqlCommand(
                    "UPDATE to_do SET name = @name, text = @text WHERE todo_id = @id", connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@text", text);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message);
            }
        }

        private void buttonsave_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста.");
                return;
            }

            dataGridView1.EndEdit();

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.DataBoundItem is not DataRowView view)
                    {
                        continue;
                    }

                    if (!TryReadRow(row, out string name, out string text))
                    {
                        return;
                    }

                    using var command = new MySqlCommand(
                        "UPDATE to_do SET name = @name, text = @text WHERE todo_id = @id", connection);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@text", text);
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(view.Row["todo_id"]));
                    command.ExecuteNonQuery();
                }

                LoadData();
                MessageBox.Show("Сохранено.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}

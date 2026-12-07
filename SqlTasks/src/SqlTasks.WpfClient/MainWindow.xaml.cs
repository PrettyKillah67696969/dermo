using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SqlTasks.WpfClient;

public partial class MainWindow : Window
{
    private readonly ApiClient _api;
    private readonly ObservableCollection<TaskRow> _rows = new();

    public MainWindow(ApiClient api, string username)
    {
        InitializeComponent();
        _api = api;
        UserText.Text = "Пользователь: " + username;
        TasksGrid.ItemsSource = _rows;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var topics = await _api.GetTopicsAsync();
            var tasks = await _api.GetTasksAsync();

            NewTopicBox.ItemsSource = topics;
            EditTopicBox.ItemsSource = topics;

            if (NewTopicBox.SelectedIndex < 0 && topics.Count > 0)
            {
                NewTopicBox.SelectedIndex = 0;
            }

            _rows.Clear();
            foreach (var task in tasks)
            {
                _rows.Add(TaskRow.From(task));
            }

            EditGroup.IsEnabled = false;
            SetStatus($"Загружено задач: {tasks.Count}.", false);
        }
        catch (Exception exception)
        {
            SetStatus(exception.Message, true);
        }
    }

    private void TasksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TasksGrid.SelectedItem is not TaskRow row)
        {
            EditGroup.IsEnabled = false;
            EditTitleBox.Text = string.Empty;
            EditDoneBox.IsChecked = false;
            return;
        }

        EditGroup.IsEnabled = true;
        EditTitleBox.Text = row.Title;
        EditTopicBox.SelectedValue = row.TopicId;
        EditDoneBox.IsChecked = row.IsDone;
    }

    private async void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var title = NewTitleBox.Text.Trim();
        if (title.Length == 0)
        {
            SetStatus("Введите название задачи.", true);
            return;
        }

        if (NewTopicBox.SelectedValue is not int topicId)
        {
            SetStatus("Выберите тему.", true);
            return;
        }

        try
        {
            await _api.CreateTaskAsync(title, topicId);
            NewTitleBox.Text = string.Empty;
            await LoadAsync();
            SetStatus("Задача добавлена.", false);
        }
        catch (Exception exception)
        {
            SetStatus(exception.Message, true);
        }
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (TasksGrid.SelectedItem is not TaskRow row)
        {
            SetStatus("Выберите задачу в списке.", true);
            return;
        }

        var title = EditTitleBox.Text.Trim();
        if (title.Length == 0)
        {
            SetStatus("Введите название задачи.", true);
            return;
        }

        if (EditTopicBox.SelectedValue is not int topicId)
        {
            SetStatus("Выберите тему.", true);
            return;
        }

        try
        {
            await _api.UpdateTaskAsync(row.Id, title, topicId, EditDoneBox.IsChecked == true);
            await LoadAsync();
            SetStatus("Изменения сохранены.", false);
        }
        catch (Exception exception)
        {
            SetStatus(exception.Message, true);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (TasksGrid.SelectedItem is not TaskRow row)
        {
            SetStatus("Выберите задачу в списке.", true);
            return;
        }

        var confirm = MessageBox.Show(
            $"Удалить задачу «{row.Title}»?",
            "Удаление",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _api.DeleteTaskAsync(row.Id);
            await LoadAsync();
            SetStatus("Задача удалена.", false);
        }
        catch (Exception exception)
        {
            SetStatus(exception.Message, true);
        }
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) => await LoadAsync();

    private async void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        await _api.LogoutAsync();
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    private void SetStatus(string text, bool isError)
    {
        StatusText.Text = text;
        StatusText.Foreground = isError ? Brushes.DarkRed : Brushes.DimGray;
    }
}

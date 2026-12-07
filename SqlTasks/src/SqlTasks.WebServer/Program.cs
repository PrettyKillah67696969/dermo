using SqlTasks.Application.Services;
using SqlTasks.Infrastructure.Data;
using SqlTasks.Infrastructure.Repositories;
using SqlTasks.WebServer;

var config = AppConfig.Load();
var passwordHasher = new Pbkdf2PasswordHasher();

if (config.Database.AutoInitialize)
{
    try
    {
        var initializer = new DatabaseInitializer(config.Database.ConnectionString, passwordHasher);
        await initializer.InitializeAsync();
        Console.WriteLine("База данных готова.");
    }
    catch (Exception exception)
    {
        Console.WriteLine("Не удалось подготовить базу данных: " + exception.Message);
        Console.WriteLine("Проверьте строку подключения в appsettings.json.");
        return 1;
    }
}

var connectionFactory = new MySqlConnectionFactory(config.Database.ConnectionString);
var userRepository = new MySqlUserRepository(connectionFactory);
var taskRepository = new MySqlTaskRepository(connectionFactory);
var topicRepository = new MySqlSqlTopicRepository(connectionFactory);

var tokenService = new TokenService();
var authService = new AuthService(userRepository, passwordHasher, tokenService);
var taskService = new TaskService(taskRepository, topicRepository);

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

var staticRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
var server = new ApiServer(config.Server.Prefix, authService, taskService, staticRoot);

await server.RunAsync(cancellation.Token);
return 0;

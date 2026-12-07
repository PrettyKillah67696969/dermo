# SqlTasks

Учебный проект по документу «Очень важно пипец как.docx»: список задач по темам SQL.
Есть REST API на `HttpListener`, веб-клиент из одного HTML-файла и WPF-клиент с окном входа.

## Что реализовано

- Слои `Domain`, `Application`, `Infrastructure`, `WebServer` и отдельный `WpfClient`.
- MySQL без ORM: репозитории с параметризованными SQL-запросами (`MySqlConnector`).
- Авторизация по логину и паролю, токены в памяти сервера, срок жизни 8 часов.
- CRUD задач с проверкой владельца: чужую задачу изменить или удалить нельзя.
- Пароли хранятся как PBKDF2-хеш (SHA-256, 100 000 итераций, соль).
- Веб-клиент и WPF-клиент используют один и тот же API.

## Структура

```
database/schema.sql                     схема базы (необязательно, сервер умеет сам)
src/SqlTasks.Domain                     сущности User, SqlTopic, TaskItem и интерфейсы репозиториев
src/SqlTasks.Application                авторизация, токены, бизнес-логика задач
src/SqlTasks.Infrastructure             MySQL-репозитории и инициализация базы
src/SqlTasks.WebServer                  HttpListener, REST API, раздача wwwroot/index.html
src/SqlTasks.WpfClient                  окно входа и главное окно
```

## Требования

- Windows.
- .NET 8 SDK (проект собирается и на .NET 9 SDK).
- MySQL 8.x с запущенной службой.

## Настройка

Скопируйте `src/SqlTasks.WebServer/appsettings.example.json` в
`src/SqlTasks.WebServer/appsettings.json` и укажите пароль пользователя MySQL.
Файл `appsettings.json` не попадает в репозиторий.

```json
{
  "Database": {
    "ConnectionString": "Server=localhost;Port=3306;User ID=root;Password=ВАШ_ПАРОЛЬ;Database=sqltasks;CharSet=utf8mb4;",
    "AutoInitialize": true
  },
  "Server": {
    "Prefix": "http://localhost:5000/"
  }
}
```

При `AutoInitialize: true` сервер при старте сам:

1. создаёт базу `sqltasks`, если её нет;
2. создаёт таблицы `Users`, `SqlTopics`, `Tasks`;
3. добавляет 8 тем по SQL;
4. добавляет пользователя `admin` с паролем `admin123` и три демо-задачи.

Если база уже создана вручную по `database/schema.sql`, таблицы и темы не дублируются.
Пользователь `admin` всё равно будет добавлен, если таблица `Users` пуста.

## Запуск

Сервер и веб-клиент:

```powershell
dotnet run --project src/SqlTasks.WebServer
```

Откройте <http://localhost:5000/> и войдите как `admin` / `admin123`.

WPF-клиент (сервер должен быть запущен):

```powershell
dotnet run --project src/SqlTasks.WpfClient
```

Сборка всего решения:

```powershell
dotnet build SqlTasks.sln
```

## API

| Метод  | Путь                | Доступ  | Описание                     |
|--------|---------------------|---------|------------------------------|
| GET    | `/api/health`       | без токена | проверка сервера          |
| POST   | `/api/auth/login`   | без токена | вход, возвращает токен    |
| POST   | `/api/auth/logout`  | токен   | выход, токен отзывается      |
| GET    | `/api/tasks`        | токен   | задачи текущего пользователя |
| POST   | `/api/tasks`        | токен   | создать задачу               |
| PUT    | `/api/tasks/{id}`   | токен   | изменить задачу              |
| DELETE | `/api/tasks/{id}`   | токен   | удалить задачу               |
| GET    | `/api/topics`       | токен   | список тем                   |

Вход:

```http
POST /api/auth/login
Content-Type: application/json

{ "username": "admin", "password": "admin123" }
```

Дальше токен передаётся заголовком:

```http
Authorization: Bearer <token>
```

Создание задачи:

```http
POST /api/tasks
Authorization: Bearer <token>
Content-Type: application/json

{ "title": "Повторить JOIN", "topicId": 2 }
```

Изменение задачи:

```http
PUT /api/tasks/1
Authorization: Bearer <token>
Content-Type: application/json

{ "title": "Повторить JOIN", "topicId": 2, "isDone": true }
```

Ошибки возвращаются в виде `{ "error": "текст" }` с кодом 400, 401, 404 или 500.

## Примечания

- В ER-наброске поле `Password` было `VARCHAR(45)`. Для PBKDF2-хеша оно расширено до `VARCHAR(255)`.
- В наброске у `Tasks` указано «2 more...»; добавлены поля `IsDone` и `CreatedAt`.
- Токены хранятся в памяти, поэтому после перезапуска сервера нужно войти заново.
- Если `HttpListener` выдаёт «Отказано в доступе», один раз выполните от имени администратора:
  `netsh http add urlacl url=http://localhost:5000/ user=%USERNAME%`.
  В текущей конфигурации с префиксом `localhost` это обычно не требуется.

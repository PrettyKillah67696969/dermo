### WebTask API

Веб-сервер на C# (.NET 8) с задачами и стори. Сайт открывается через POST-запрос, API тестируется в Postman.

### Быстрый старт

```
git clone https://github.com/PrettyKillah67696969/dermo.git
cd dermo/Web
dotnet run
```

Сервер запустится на `http://localhost:8080/`.

Вход: логин `adm`, пароль `321321mistral`.

Подробная инструкция — в файле `ИНСТРУКЦИЯ.txt`.

### Структура

```
Web/                     # веб-сервер и API
├── Program.cs           # сервер и API
├── EmbeddedSite.cs
├── WebServer.csproj
├── wwwroot/index.html   # сайт
└── database.sql         # MySQL: user, to_do, stori

Desktop/                 # десктопный клиент (WinForms)
└── DANILKA_RUDIK_DANILAKA/

Todo/                    # отчёт
└── Отчёт.docx
```

### Эндпоинты API

| Метод | URL | Описание |
|---|---|---|
| POST | `/` | Отдаёт сайт (HTML) |
| POST | `/api/auth` | Вход, возвращает токен |
| GET | `/api/todos` | Список задач (нужен токен) |
| POST | `/api/todos` | Добавить задачу (нужен токен) |
| PUT | `/api/todos/{id}` | Изменить задачу (нужен токен) |
| DELETE | `/api/todos/{id}` | Удалить задачу (нужен токен) |
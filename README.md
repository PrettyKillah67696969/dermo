# dermo

Учебный проект: десктопный клиент на WinForms и веб-сервер на HttpListener, общая база MySQL.

## Состав

- `Desktop/DANILKA_RUDIK_DANILAKA` — WinForms: вход, список задач, добавление, удаление, изменение.
- `Web` — сервер: отдаёт страницу с тем же функционалом и REST API.
- `database.sql` — схема и тестовые данные.
- `dermo.sln` — решение с обоими проектами.

## Запуск

1. MySQL 8, импортировать `database.sql` — создаёт базу `dobrota` с таблицами `user`, `to_do`, `stori`.
2. Веб: `dotnet run --project Web`, открыть http://localhost:8080/
3. Десктоп: открыть `dermo.sln` в Visual Studio и запустить `DANILKA_RUDIK_DANILAKA`.

Вход в обоих клиентах: `adm` / `321321mistral`.

Строка подключения по умолчанию — `server=localhost;user=root;password=root;database=dobrota;`.
Для веб-сервера её можно заменить переменной окружения `DERMO_DB`. Если MySQL недоступен,
сервер работает с задачами в памяти и сообщает об этом при старте.

## API

| Метод | URL | Описание |
|---|---|---|
| GET, POST | `/` | страница |
| POST | `/api/auth` | вход, возвращает токен |
| POST | `/api/logout` | отзывает токен |
| GET | `/api/todos` | список задач |
| POST | `/api/todos` | добавить задачу |
| PUT | `/api/todos/{id}` | изменить задачу |
| DELETE | `/api/todos/{id}` | удалить задачу |

Запросы к `/api/todos` требуют заголовок `Authorization: Bearer <token>`. Токен действует 8 часов.

Проверка в Postman: `POST http://localhost:8080/api/auth` с телом
`{"login":"adm","password":"321321mistral"}`, затем `GET http://localhost:8080/api/todos`
с заголовком `Authorization: Bearer <полученный токен>`.

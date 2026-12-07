CREATE DATABASE IF NOT EXISTS sqltasks
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE sqltasks;

CREATE TABLE IF NOT EXISTS Users (
    id INT NOT NULL AUTO_INCREMENT,
    Username VARCHAR(45) NOT NULL,
    Password VARCHAR(255) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY ux_users_username (Username)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE IF NOT EXISTS SqlTopics (
    Id INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(45) NOT NULL,
    Description VARCHAR(255) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY ux_topics_name (Name)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE IF NOT EXISTS Tasks (
    id INT NOT NULL AUTO_INCREMENT,
    Users_id INT NOT NULL,
    SqlTopics_id INT NOT NULL,
    Title VARCHAR(45) NOT NULL,
    IsDone TINYINT(1) NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY ix_tasks_user (Users_id),
    KEY ix_tasks_topic (SqlTopics_id),
    CONSTRAINT fk_tasks_user FOREIGN KEY (Users_id) REFERENCES Users (id) ON DELETE CASCADE,
    CONSTRAINT fk_tasks_topic FOREIGN KEY (SqlTopics_id) REFERENCES SqlTopics (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

INSERT IGNORE INTO SqlTopics (Name, Description) VALUES
    ('SELECT', 'Выборка данных: WHERE, ORDER BY, LIMIT'),
    ('JOIN', 'Соединение таблиц: INNER, LEFT, RIGHT'),
    ('GROUP BY', 'Группировка и агрегатные функции COUNT, SUM, AVG'),
    ('INSERT', 'Добавление строк в таблицу'),
    ('UPDATE', 'Изменение существующих строк'),
    ('DELETE', 'Удаление строк и условие WHERE'),
    ('CREATE TABLE', 'Создание таблиц, типы данных, ограничения'),
    ('ALTER TABLE', 'Изменение структуры таблицы');

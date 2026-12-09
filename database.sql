CREATE DATABASE IF NOT EXISTS dobrota CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE dobrota;

DROP TABLE IF EXISTS stori;
DROP TABLE IF EXISTS to_do;
DROP TABLE IF EXISTS user;

CREATE TABLE user (
  user_id int NOT NULL AUTO_INCREMENT,
  login varchar(256) DEFAULT NULL,
  passwodl varchar(256) DEFAULT NULL,
  is_blocked tinyint DEFAULT NULL,
  is_admin tinyint DEFAULT NULL,
  PRIMARY KEY (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE to_do (
  todo_id int NOT NULL AUTO_INCREMENT,
  name varchar(45) NOT NULL,
  text varchar(500) NOT NULL,
  created_at datetime NOT NULL,
  User_idUser int NOT NULL,
  is_done tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (todo_id),
  KEY fk_todo_user (User_idUser),
  CONSTRAINT fk_todo_user FOREIGN KEY (User_idUser) REFERENCES user (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE stori (
  stori_id int NOT NULL AUTO_INCREMENT,
  name varchar(255) NOT NULL,
  text varchar(1000) NOT NULL,
  is_done tinyint(1) NOT NULL DEFAULT 0,
  created_at datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (stori_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO user (login, passwodl, is_blocked, is_admin) VALUES
('adm', '321321mistral', 0, 1);

INSERT INTO to_do (name, text, created_at, User_idUser, is_done) VALUES
('Изучить C#', 'Изучил синтаксис и ООП на C#', NOW(), 1, 0),
('Изучить работу с MySql без ORM', 'Работа с MySQL через чистый SQL', NOW(), 1, 0),
('Понять основы чистой архитектуры', 'Разобрался со слоями чистой архитектуры', NOW(), 1, 0),
('Освоить HttpListener', 'Настроил HttpListener и роутинг', NOW(), 1, 0),
('Разобраться с авторизацией', 'Сделал авторизацию и токены', NOW(), 1, 0),
('Освоить Postman', 'Тестировал API в Postman', NOW(), 1, 0);

INSERT INTO stori (name, text, is_done) VALUES
('Стори', 'Изучить C#', 0),
('Стори', 'Изучить работу с MySql без ORM', 0),
('Стори', 'Понять основы чистой архитектуры', 0),
('Стори', 'Освоить HttpListener', 0),
('Стори', 'Разобраться с авторизацией', 0),
('Стори', 'Освоить Postman', 0);

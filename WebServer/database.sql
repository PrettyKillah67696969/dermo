-- MySQL dump 10.13  Distrib 8.0.44, for Win64 (x86_64)
--
-- Host: localhost    Database: dobrota
-- ------------------------------------------------------
-- Server version	8.4.7

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

-- --------------------------------------------------------
-- Таблица задач (с галочкой is_done)
-- --------------------------------------------------------

DROP TABLE IF EXISTS `to_do`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `to_do` (
  `todo_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  `text` varchar(500) NOT NULL,
  `created_at` datetime NOT NULL,
  `User_idUser` int NOT NULL,
  `is_done` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`todo_id`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `to_do`
--

LOCK TABLES `to_do` WRITE;
/*!40000 ALTER TABLE `to_do` DISABLE KEYS */;
INSERT INTO `to_do` (`name`, `text`, `created_at`, `User_idUser`, `is_done`) VALUES
('Изучить C#', 'Изучил синтаксис и ООП на C#', NOW(), 1, 0),
('Изучить работу с MySql без ORM', 'Работа с MySQL через чистый SQL', NOW(), 1, 0),
('Понять основы чистой архитектуры', 'Разобрался со слоями чистой архитектуры', NOW(), 1, 0),
('Освоить HttpListener', 'Настроил HttpListener и роутинг', NOW(), 1, 0),
('Разобраться с авторизацией', 'Сделал авторизацию и токены', NOW(), 1, 0),
('Освоить Postman', 'Тестировал API в Postman', NOW(), 1, 0);
/*!40000 ALTER TABLE `to_do` ENABLE KEYS */;
UNLOCK TABLES;

-- --------------------------------------------------------
-- Таблица стори (только стори, с галочкой is_done)
-- --------------------------------------------------------

DROP TABLE IF EXISTS `stori`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `stori` (
  `stori_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(255) NOT NULL,
  `text` varchar(1000) NOT NULL,
  `is_done` tinyint(1) NOT NULL DEFAULT 0,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`stori_id`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `stori`
--

LOCK TABLES `stori` WRITE;
/*!40000 ALTER TABLE `stori` DISABLE KEYS */;
INSERT INTO `stori` (`name`, `text`, `is_done`) VALUES
('Стори', 'Изучить C#', 0),
('Стори', 'Изучить работу с MySql без ORM', 0),
('Стори', 'Понять основы чистой архитектуры', 0),
('Стори', 'Освоить HttpListener', 0),
('Стори', 'Разобраться с авторизацией', 0),
('Стори', 'Освоить Postman', 0);
/*!40000 ALTER TABLE `stori` ENABLE KEYS */;
UNLOCK TABLES;

-- --------------------------------------------------------
-- Таблица user
-- --------------------------------------------------------

DROP TABLE IF EXISTS `user`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `login` varchar(256) DEFAULT NULL,
  `passwodl` varchar(256) DEFAULT NULL,
  `is_blocked` tinyint DEFAULT NULL,
  `is_admin` tinyint DEFAULT NULL,
  PRIMARY KEY (`user_id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb3;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `user`
--

LOCK TABLES `user` WRITE;
/*!40000 ALTER TABLE `user` DISABLE KEYS */;
INSERT INTO `user` VALUES (1,'adm','321321mistral',0,1);
/*!40000 ALTER TABLE `user` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-30 12:06:31
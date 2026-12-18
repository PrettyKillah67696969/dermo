-- MySQL dump 10.13  Distrib 8.0.44, for Win64 (x86_64)
--
-- Host: localhost    Database: production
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

--
-- Table structure for table `contractors`
--

DROP TABLE IF EXISTS `contractors`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `contractors` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `code` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Код из Заказчики.json',
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `inn` varchar(12) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `address` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(30) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `type` enum('Покупатель','Поставщик','Исполнитель') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Покупатель',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `contractors`
--

LOCK TABLES `contractors` WRITE;
/*!40000 ALTER TABLE `contractors` DISABLE KEYS */;
INSERT INTO `contractors` VALUES (1,NULL,'ООО \"Поставка\"','','г.Пятигорск','+79198634592','Поставщик'),(2,NULL,'ООО \"Кинотеатр Квант\"','26320045123','г. Железноводск, ул. Мира, 123','+79884581555','Покупатель'),(3,NULL,'ООО \"Ромашка\"','4140784214',' г. Омск, ул. Строителей, 294','+79882584546','Поставщик'),(8,NULL,'ООО \"Новый JDTO\"','26320045111','г. Железноводсу','+79884581555','Покупатель'),(9,NULL,'ООО \"Ипподром\"','5874045632','г. Уфа, ул. Набережная,  37','+79627486389','Поставщик'),(10,NULL,'ООО \"Ассоль\"','2629011278','г. Калуга, ул. Пушкина, 94','+79184572398','Покупатель'),(11,'K-011','ООО \"ТД Вершина\"','7701234567','г. Москва, ул. Промышленная, 15','+74951234567','Исполнитель');
/*!40000 ALTER TABLE `contractors` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `customer_order_items`
--

DROP TABLE IF EXISTS `customer_order_items`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customer_order_items` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `order_id` int unsigned NOT NULL,
  `product_id` int unsigned NOT NULL,
  `quantity` decimal(12,4) NOT NULL,
  `unit_id` int unsigned DEFAULT NULL COMMENT 'NULL = взять из nomenclature',
  `price` decimal(12,2) NOT NULL COMMENT 'Цена без скидки',
  `discount` decimal(12,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`id`),
  KEY `fk_oi_order` (`order_id`),
  KEY `fk_oi_product` (`product_id`),
  KEY `fk_oi_unit` (`unit_id`),
  CONSTRAINT `fk_oi_order` FOREIGN KEY (`order_id`) REFERENCES `customer_orders` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_oi_product` FOREIGN KEY (`product_id`) REFERENCES `nomenclature` (`id`),
  CONSTRAINT `fk_oi_unit` FOREIGN KEY (`unit_id`) REFERENCES `units` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customer_order_items`
--

LOCK TABLES `customer_order_items` WRITE;
/*!40000 ALTER TABLE `customer_order_items` DISABLE KEYS */;
INSERT INTO `customer_order_items` VALUES (1,1,1,10.0000,1,12500.00,500.00),(2,1,3,10.0000,1,6400.00,0.00),(3,2,2,5.0000,1,8900.00,400.00),(4,3,1,4.0000,1,12500.00,0.00),(5,3,2,6.0000,1,8900.00,200.00);
/*!40000 ALTER TABLE `customer_order_items` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `customer_orders`
--

DROP TABLE IF EXISTS `customer_orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customer_orders` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `number` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `order_date` date NOT NULL,
  `contractor_id` int unsigned DEFAULT NULL COMMENT 'Покупатель (ИП Томилин)',
  `executor_id` int unsigned DEFAULT NULL COMMENT 'Исполнитель/Изготовитель (ООО ТД Вершина)',
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_co_number` (`number`),
  KEY `fk_co_contractor` (`contractor_id`),
  KEY `fk_co_executor` (`executor_id`),
  CONSTRAINT `fk_co_contractor` FOREIGN KEY (`contractor_id`) REFERENCES `contractors` (`id`),
  CONSTRAINT `fk_co_executor` FOREIGN KEY (`executor_id`) REFERENCES `contractors` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `customer_orders`
--

LOCK TABLES `customer_orders` WRITE;
/*!40000 ALTER TABLE `customer_orders` DISABLE KEYS */;
INSERT INTO `customer_orders` VALUES (1,'ЗК-2026-001','2026-12-01',2,11),(2,'ЗК-2026-002','2026-12-05',8,11),(3,'ЗК-2026-003','2026-12-10',10,11);
/*!40000 ALTER TABLE `customer_orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `nomenclature`
--

DROP TABLE IF EXISTS `nomenclature`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `nomenclature` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `code` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `unit_id` int unsigned NOT NULL,
  `type` enum('Продукция','Материал','Операция') COLLATE utf8mb4_unicode_ci NOT NULL,
  `price` decimal(12,2) DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_nom_code` (`code`),
  KEY `fk_nom_unit` (`unit_id`),
  CONSTRAINT `fk_nom_unit` FOREIGN KEY (`unit_id`) REFERENCES `units` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `nomenclature`
--

LOCK TABLES `nomenclature` WRITE;
/*!40000 ALTER TABLE `nomenclature` DISABLE KEYS */;
INSERT INTO `nomenclature` VALUES (1,'PRD-001','Стол офисный \"Лофт\"',1,'Продукция',12500.00),(2,'PRD-002','Стеллаж металлический СМ-4',1,'Продукция',8900.00),(3,'PRD-003','Тумба подкатная ТП-3',1,'Продукция',6400.00),(4,'MAT-001','ЛДСП 16мм Дуб Сонома',4,'Материал',1850.00),(5,'MAT-002','Профиль стальной 40х20мм',4,'Материал',320.00),(6,'MAT-003','Краска порошковая черная матовая',2,'Материал',650.00),(7,'MAT-004','Кромка ПВХ 2мм',4,'Материал',45.00),(8,'MAT-005','Комплект крепежа и фурнитуры',6,'Материал',280.00),(9,'MAT-006','Колесики мебельные (набор 4 шт)',6,'Материал',410.00),(10,'OPR-001','Раскрой и кромление ЛДСП',5,'Операция',900.00),(11,'OPR-002','Резка и сварка металлокаркаса',5,'Операция',1200.00),(12,'OPR-003','Порошковая покраска',5,'Операция',1100.00),(13,'OPR-004','Контрольная сборка и упаковка',5,'Операция',750.00);
/*!40000 ALTER TABLE `nomenclature` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `production_order_materials`
--

DROP TABLE IF EXISTS `production_order_materials`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `production_order_materials` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `production_id` int unsigned NOT NULL,
  `material_id` int unsigned NOT NULL COMMENT 'Ссылка на nomenclature (type=Материал)',
  `quantity` decimal(12,4) NOT NULL,
  `unit_id` int unsigned DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_pom_prod` (`production_id`),
  KEY `fk_pom_mat` (`material_id`),
  KEY `fk_pom_unit` (`unit_id`),
  CONSTRAINT `fk_pom_mat` FOREIGN KEY (`material_id`) REFERENCES `nomenclature` (`id`),
  CONSTRAINT `fk_pom_prod` FOREIGN KEY (`production_id`) REFERENCES `production_orders` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_pom_unit` FOREIGN KEY (`unit_id`) REFERENCES `units` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `production_order_materials`
--

LOCK TABLES `production_order_materials` WRITE;
/*!40000 ALTER TABLE `production_order_materials` DISABLE KEYS */;
INSERT INTO `production_order_materials` VALUES (1,1,4,15.0000,4),(2,1,5,42.0000,4),(3,1,6,4.0000,2),(4,1,7,50.0000,4),(5,1,8,10.0000,6),(6,2,4,12.0000,4),(7,2,7,65.0000,4),(8,2,8,10.0000,6),(9,2,9,10.0000,6),(10,3,4,22.0000,4),(11,3,5,88.0000,4),(12,3,6,7.7000,2),(13,3,8,11.0000,6);
/*!40000 ALTER TABLE `production_order_materials` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `production_order_operations`
--

DROP TABLE IF EXISTS `production_order_operations`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `production_order_operations` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `production_id` int unsigned NOT NULL,
  `operation_id` int unsigned NOT NULL COMMENT 'Ссылка на nomenclature (type=Операция)',
  `quantity` decimal(12,4) NOT NULL,
  `time_norm` decimal(12,4) DEFAULT NULL COMMENT 'Норма времени',
  `unit_id` int unsigned DEFAULT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_poo_prod` (`production_id`),
  KEY `fk_poo_op` (`operation_id`),
  KEY `fk_poo_unit` (`unit_id`),
  CONSTRAINT `fk_poo_op` FOREIGN KEY (`operation_id`) REFERENCES `nomenclature` (`id`),
  CONSTRAINT `fk_poo_prod` FOREIGN KEY (`production_id`) REFERENCES `production_orders` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_poo_unit` FOREIGN KEY (`unit_id`) REFERENCES `units` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `production_order_operations`
--

LOCK TABLES `production_order_operations` WRITE;
/*!40000 ALTER TABLE `production_order_operations` DISABLE KEYS */;
INSERT INTO `production_order_operations` VALUES (1,1,10,10.0000,15.0000,5),(2,1,11,10.0000,20.0000,5),(3,1,12,10.0000,10.0000,5),(4,1,13,10.0000,5.0000,5),(5,2,10,10.0000,12.0000,5),(6,2,13,10.0000,8.0000,5),(7,3,11,11.0000,27.5000,5),(8,3,12,11.0000,16.5000,5);
/*!40000 ALTER TABLE `production_order_operations` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `production_orders`
--

DROP TABLE IF EXISTS `production_orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `production_orders` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `number` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `order_date` date NOT NULL,
  `start_date` date DEFAULT NULL,
  `department` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL COMMENT 'Основное подразделение',
  `product_id` int unsigned NOT NULL COMMENT 'Готовое изделие',
  `quantity` decimal(12,4) NOT NULL,
  `unit_id` int unsigned DEFAULT NULL COMMENT 'NULL = из nomenclature',
  `executor` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_po_number` (`number`),
  KEY `fk_po_product` (`product_id`),
  KEY `fk_po_unit` (`unit_id`),
  CONSTRAINT `fk_po_product` FOREIGN KEY (`product_id`) REFERENCES `nomenclature` (`id`),
  CONSTRAINT `fk_po_unit` FOREIGN KEY (`unit_id`) REFERENCES `units` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `production_orders`
--

LOCK TABLES `production_orders` WRITE;
/*!40000 ALTER TABLE `production_orders` DISABLE KEYS */;
INSERT INTO `production_orders` VALUES (1,'ПЗ-2026-001','2026-12-02','2026-12-03','Цех металлоконструкций и мебели',1,10.0000,1,'Смирнов А.В.'),(2,'ПЗ-2026-002','2026-12-02','2026-12-04','Столярный цех',3,10.0000,1,'Кузнецов И.П.'),(3,'ПЗ-2026-003','2026-12-06','2026-12-07','Цех металлоконструкций и мебели',2,11.0000,1,'Смирнов А.В.');
/*!40000 ALTER TABLE `production_orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `specification`
--

DROP TABLE IF EXISTS `specification`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `specification` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `product_id` int unsigned NOT NULL COMMENT 'Готовое изделие',
  `component_id` int unsigned NOT NULL COMMENT 'Материал или операция',
  `kind` enum('Материал','Операция') COLLATE utf8mb4_unicode_ci NOT NULL,
  `quantity` decimal(12,4) NOT NULL COMMENT 'Кол-во',
  `time_norm` decimal(12,4) DEFAULT NULL COMMENT 'Норма времени (для операций)',
  `unit_id` int unsigned DEFAULT NULL,
  `manufacturer_id` int unsigned DEFAULT NULL COMMENT 'Изготовитель (ООО ТД Вершина)',
  PRIMARY KEY (`id`),
  KEY `fk_spec_product` (`product_id`),
  KEY `fk_spec_component` (`component_id`),
  KEY `fk_spec_unit` (`unit_id`),
  KEY `fk_spec_manufacturer` (`manufacturer_id`),
  CONSTRAINT `fk_spec_component` FOREIGN KEY (`component_id`) REFERENCES `nomenclature` (`id`),
  CONSTRAINT `fk_spec_manufacturer` FOREIGN KEY (`manufacturer_id`) REFERENCES `contractors` (`id`),
  CONSTRAINT `fk_spec_product` FOREIGN KEY (`product_id`) REFERENCES `nomenclature` (`id`),
  CONSTRAINT `fk_spec_unit` FOREIGN KEY (`unit_id`) REFERENCES `units` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=22 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `specification`
--

LOCK TABLES `specification` WRITE;
/*!40000 ALTER TABLE `specification` DISABLE KEYS */;
INSERT INTO `specification` VALUES (1,1,4,'Материал',1.5000,NULL,4,11),(2,1,5,'Материал',4.2000,NULL,4,11),(3,1,6,'Материал',0.4000,NULL,2,11),(4,1,7,'Материал',5.0000,NULL,4,11),(5,1,8,'Материал',1.0000,NULL,6,11),(6,1,10,'Операция',1.0000,1.5000,5,11),(7,1,11,'Операция',1.0000,2.0000,5,11),(8,1,12,'Операция',1.0000,1.0000,5,11),(9,1,13,'Операция',1.0000,0.5000,5,11),(10,2,4,'Материал',2.0000,NULL,4,11),(11,2,5,'Материал',8.0000,NULL,4,11),(12,2,6,'Материал',0.7000,NULL,2,11),(13,2,8,'Материал',1.0000,NULL,6,11),(14,2,11,'Операция',1.0000,2.5000,5,11),(15,2,12,'Операция',1.0000,1.5000,5,11),(16,3,4,'Материал',1.2000,NULL,4,11),(17,3,7,'Материал',6.5000,NULL,4,11),(18,3,8,'Материал',1.0000,NULL,6,11),(19,3,9,'Материал',1.0000,NULL,6,11),(20,3,10,'Операция',1.0000,1.2000,5,11),(21,3,13,'Операция',1.0000,0.8000,5,11);
/*!40000 ALTER TABLE `specification` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `units`
--

DROP TABLE IF EXISTS `units`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `units` (
  `id` int unsigned NOT NULL AUTO_INCREMENT,
  `code` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'кг, шт, л, ч',
  `name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_units_code` (`code`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `units`
--

LOCK TABLES `units` WRITE;
/*!40000 ALTER TABLE `units` DISABLE KEYS */;
INSERT INTO `units` VALUES (1,'шт','Штука'),(2,'кг','Килограмм'),(3,'л','Литр'),(4,'м','Метр'),(5,'ч','Час'),(6,'упак','Упаковка');
/*!40000 ALTER TABLE `units` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-18 11:55:53

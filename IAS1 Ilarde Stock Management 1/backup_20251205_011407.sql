-- MySQL dump 10.13  Distrib 9.5.0, for Win64 (x86_64)
--
-- Host: localhost    Database: authorize_db
-- ------------------------------------------------------
-- Server version	9.5.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
SET @MYSQLDUMP_TEMP_LOG_BIN = @@SESSION.SQL_LOG_BIN;
SET @@SESSION.SQL_LOG_BIN= 0;

--
-- GTID state at the beginning of the backup 
--

SET @@GLOBAL.GTID_PURGED=/*!80000 '+'*/ '18243eb5-cdb1-11f0-9a13-244bfeb9d06d:1-162';

--
-- Current Database: `authorize_db`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `authorize_db` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `authorize_db`;

--
-- Table structure for table `audit_tbl`
--

DROP TABLE IF EXISTS `audit_tbl`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `audit_tbl` (
  `userid` int DEFAULT NULL,
  `username` varchar(45) DEFAULT NULL,
  `role` varchar(45) DEFAULT NULL,
  `logDate` datetime DEFAULT NULL,
  `auditActivity` varchar(45) DEFAULT NULL,
  `details` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `audit_tbl`
--

LOCK TABLES `audit_tbl` WRITE;
/*!40000 ALTER TABLE `audit_tbl` DISABLE KEYS */;
INSERT INTO `audit_tbl` VALUES (-1,'','','2025-12-04 19:19:22','Viewed stock items.',''),(-1,'','','2025-12-04 19:19:32','Added stock item.','brand=\"Ga\", product=\"Te\", qty=\"22\", '),(-1,'','','2025-12-04 19:19:33','Viewed stock items.',''),(-1,'','','2025-12-04 19:25:52','Viewed stock items.',''),(-1,'','','2025-12-04 19:26:31','Error updating stock.','brand=\"computer\", product=\"hewlette packard\", qty=\"12\", '),(-1,'','','2025-12-04 19:26:52','Viewed stock items.',''),(-1,'','','2025-12-04 19:27:13','Error updating stock.','brand=\"hewlette packard\", product=\"cpu\", qty=\"12\", '),(-1,'','','2025-12-04 19:27:59','Viewed stock items.',''),(-1,'','','2025-12-04 19:28:10','Error updating stock.','brand=\"hewlette packard\", product=\"cpu\", qty=\"12\", '),(-1,'','','2025-12-04 19:29:30','Viewed stock items.',''),(-1,'','','2025-12-04 19:29:42','Error updating stock.','brand=\"acer\", product=\"cpu\", qty=\"12\", '),(-1,'','','2025-12-04 19:30:02','Viewed stock items.',''),(-1,'','','2025-12-04 19:30:08','Viewed stock items.',''),(-1,'','','2025-12-04 19:30:08','Updating stock item.','Updated values [brand=\"acer\", product=\"cpu\", qty=\"12\"], Previous values [brand=\"intel\", product=\"gpu\", qty=\"11\"]'),(-1,'','','2025-12-04 19:30:09','Viewed stock items.',''),(-1,'','','2025-12-04 19:31:07','Deleted stock item.','brand=\"telmi\", product=\"asana\", qty=\"15\", '),(-1,'','','2025-12-04 19:31:08','Viewed stock items.',''),(-1,'','','2025-12-04 19:41:03','Viewed stock items.',''),(-1,'','','2025-12-04 19:41:27','Viewed stock items.',''),(-1,'','','2025-12-04 19:41:29','Viewed stock items.',''),(-1,'','','2025-12-04 20:35:24','User created','username=\"austineeee\", status=\"Pending\", role=\"User\", '),(-1,'','','2025-12-04 20:35:27','Viewed stock items.',''),(-1,'','','2025-12-04 20:35:32','Viewed stock items.',''),(-1,'','','2025-12-04 20:38:05','Updated user successfully','unentered values: username=\"ostine\", status=\"Pending\", role=\"User\", '),(-1,'','','2025-12-04 20:39:52','User deleted successfully','username=\"ostine\", status=\"Pending\", role=\"User\", '),(-1,'','','2025-12-04 20:40:51','Added stock item.','brand=\"intel\", product=\"intel\", qty=\"12\", '),(-1,'','','2025-12-04 20:41:04','Updating stock item.','Updated values [brand=\"intel\", product=\"gpu\", qty=\"12\"], Previous values [brand=\"intel\", product=\"gpu\", qty=\"11\"]'),(-1,'','','2025-12-04 20:41:13','Deleted stock item.','brand=\"intel\", product=\"gpu\", qty=\"12\", '),(21,'admin','Admin','2025-12-04 20:59:29','Logged in',''),(21,'admin','Admin','2025-12-04 21:04:16','Logged in',''),(-1,'','','2025-12-04 21:04:34','Logged out',''),(-1,'','','2025-12-04 21:04:34','Logged out',''),(21,'admin','Admin','2025-12-04 21:04:37','Logged in',''),(21,'admin','Admin','2025-12-04 23:46:59','Logged in',''),(21,'admin','Admin','2025-12-04 23:47:24','Logged in',''),(21,'admin','Admin','2025-12-04 23:47:37','Logged in',''),(-1,'','','2025-12-04 23:48:09','User created','username=\"admin6\", status=\"Pending\", role=\"User\", '),(-1,'','','2025-12-04 23:48:15','Logged out',''),(21,'admin','Admin','2025-12-04 23:49:46','Logged in',''),(-1,'','','2025-12-04 23:50:11','Logged out',''),(-1,'','','2025-12-04 23:50:11','Logged out',''),(21,'admin','Admin','2025-12-04 23:50:35','Logged in',''),(-1,'','','2025-12-04 23:50:43','Logged out',''),(21,'admin','Admin','2025-12-04 23:50:45','Logged in',''),(-1,'','','2025-12-04 23:51:02','Logged out',''),(-1,'','','2025-12-04 23:51:02','Logged out',''),(-1,'','','2025-12-04 23:51:02','Logged out',''),(-1,'','','2025-12-04 23:51:02','Logged out',''),(21,'admin','Admin','2025-12-04 23:51:08','Logged in',''),(-1,'','','2025-12-04 23:51:48','Logged out',''),(-1,'','','2025-12-04 23:51:48','Logged out',''),(-1,'','','2025-12-04 23:51:48','Logged out',''),(-1,'','','2025-12-04 23:51:48','Logged out',''),(-1,'','','2025-12-04 23:51:48','Logged out',''),(21,'admin','Admin','2025-12-04 23:52:03','Logged in',''),(-1,'','','2025-12-04 23:52:30','Logged out',''),(-1,'','','2025-12-04 23:52:30','Logged out',''),(-1,'','','2025-12-04 23:52:30','Logged out',''),(-1,'','','2025-12-04 23:52:30','Logged out',''),(-1,'','','2025-12-04 23:52:30','Logged out',''),(-1,'','','2025-12-04 23:52:30','Logged out',''),(21,'admin','Admin','2025-12-04 23:52:49','Logged in',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(-1,'','','2025-12-04 23:54:06','Logged out',''),(21,'admin','Admin','2025-12-05 00:04:59','Logged in',''),(21,'admin','Admin','2025-12-05 00:30:29','Logged in',''),(-1,'','','2025-12-05 00:31:04','Logged out',''),(-1,'','','2025-12-05 00:31:04','Logged out',''),(21,'admin','Admin','2025-12-05 00:42:40','Logged in',''),(-1,'','','2025-12-05 00:42:46','Logged out',''),(21,'admin','Admin','2025-12-05 01:01:33','Logged in',''),(21,'admin','Admin','2025-12-05 01:01:48','Logged in',''),(21,'admin','Admin','2025-12-05 01:13:52','Logged in','');
/*!40000 ALTER TABLE `audit_tbl` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `authorize_tbl`
--

DROP TABLE IF EXISTS `authorize_tbl`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `authorize_tbl` (
  `id` int NOT NULL AUTO_INCREMENT,
  `username` varchar(45) NOT NULL,
  `password` longtext NOT NULL,
  `status` enum('Pending','Approved','Denied') DEFAULT 'Pending',
  `role` enum('User','Admin') DEFAULT 'User',
  PRIMARY KEY (`id`),
  UNIQUE KEY `id` (`id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB AUTO_INCREMENT=26 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `authorize_tbl`
--

LOCK TABLES `authorize_tbl` WRITE;
/*!40000 ALTER TABLE `authorize_tbl` DISABLE KEYS */;
INSERT INTO `authorize_tbl` VALUES (2,'austine','c43eeb422071bda658346b8aaca71d19a08394ea87e4fd010b941f938cc77eed','Approved','Admin'),(4,'aprille','4d43a11566b2ab4c841e968969580da8f5c8a3a0eaed2ed9c2010fe35d81c8b3','Pending','User'),(5,'alexis','8elvGzILO4wSAkP7URxbpOgc8xnweWM/gnGIta5ops4=','Denied','User'),(7,'jose','8963bba37121be76662ee9d5d4ff869c711f6c945009f76da18b2e58f22b74a8','Pending','Admin'),(8,'sarah','1ca1aec7ec73667fd2db601bb647b07c3075a0c8335c768318c7fdde8c7839e6','Approved','User'),(19,'tyrone','6a41f1aa704921ff194cd56512b54868f0f56823850d3f6bc5f28b1abae3e795','Approved','Admin'),(21,'admin','c14082ec44af576a358dcfdfe8f007db6fa37817a01c0c061b64a6b6a0988576','Approved','Admin'),(24,'admin4','Admin123456_','Approved','Admin'),(25,'admin6','143dddc9bcf6d419bc6915a7f5da59157ba7211e501b1dfe69aabe4a44218090','Pending','User');
/*!40000 ALTER TABLE `authorize_tbl` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `stock_inventory`
--

DROP TABLE IF EXISTS `stock_inventory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `stock_inventory` (
  `id` int NOT NULL AUTO_INCREMENT,
  `brand` varchar(100) NOT NULL,
  `product_name` varchar(150) NOT NULL,
  `quantity` int NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `stock_inventory`
--

LOCK TABLES `stock_inventory` WRITE;
/*!40000 ALTER TABLE `stock_inventory` DISABLE KEYS */;
INSERT INTO `stock_inventory` VALUES (1,'intel','gpu',11),(4,'acer','cpu',12);
/*!40000 ALTER TABLE `stock_inventory` ENABLE KEYS */;
UNLOCK TABLES;
SET @@SESSION.SQL_LOG_BIN = @MYSQLDUMP_TEMP_LOG_BIN;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-12-05  1:15:25

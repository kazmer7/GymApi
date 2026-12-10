-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: Dec 10, 2026 at 10:27 AM
-- Server version: 13.0.2-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `gymdb`
--
CREATE DATABASE IF NOT EXISTS `gymdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `gymdb`;

-- --------------------------------------------------------

--
-- Table structure for table `lessons`
--

CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) DEFAULT NULL,
  `Trainer` varchar(50) DEFAULT NULL,
  `DurationMinutes` int(11) DEFAULT NULL,
  `Level` int(11) DEFAULT NULL,
  `RegTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `lessons`
--

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('57c47a1c-7c5e-4eb9-ae74-b2f84076191a', 'KomolyLesson', 'Cupek', 40, 2, '2026-12-10 10:29:17'),
('fc57ff09-8a65-495e-b35f-939e53f1ef00', 'KomolyLesson', 'Cupek', 40, 2, '2026-12-10 10:29:11');

-- --------------------------------------------------------

--
-- Table structure for table `memberlesson`
--

CREATE TABLE `memberlesson` (
  `MemberId` char(36) NOT NULL,
  `LessonId` char(36) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Email` varchar(60) NOT NULL,
  `City` varchar(40) NOT NULL,
  `BirthYear` int(11) NOT NULL,
  `RegTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`Id`, `Name`, `Email`, `City`, `BirthYear`, `RegTime`) VALUES
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', 'Molnár Lilla', 'molnar.lilla@edzo.hu', 'Debrecen', 1994, '2026-10-01 16:43:45'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'Szabó Gergő', 'szabo.gergo@edzo.hu', 'Eger', 1978, '2026-10-08 07:46:13'),
('42342b60-476d-5ec3-8853-230fe538914e', 'Nagy Réka', 'nagy.reka@edzo.hu', 'Debrecen', 1995, '2026-01-06 08:23:30'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'Varga Dóra', 'varga.dora@edzo.hu', 'Miskolc', 1981, '2026-09-22 17:13:11'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'Horváth Zsolt', 'horvath.zsolt@edzo.hu', 'Győr', 2002, '2026-01-07 19:13:10'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', 'Kovács Máté', 'kovacs.mate@edzo.hu', 'Miskolc', 1986, '2026-07-06 09:16:04'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'Tóth Anita', 'toth.anita@edzo.hu', 'Szeged', 1980, '2026-02-05 16:39:28'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'Kiss Péter', 'kiss.peter@edzo.hu', 'Miskolc', 1994, '2026-05-24 12:50:44');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `lessons`
--
ALTER TABLE `lessons`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD PRIMARY KEY (`MemberId`,`LessonId`),
  ADD KEY `LessonId` (`LessonId`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`Id`);

--
-- Constraints for dumped tables
--

--
-- Constraints for table `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD CONSTRAINT `1` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `2` FOREIGN KEY (`LessonId`) REFERENCES `lessons` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

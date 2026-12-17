-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Dec 17, 2026 at 12:13 PM
-- Server version: 8.0.30
-- PHP Version: 8.3.7

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `jrtrans_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `pelanggan`
--

CREATE TABLE `pelanggan` (
  `id_pelanggan` int NOT NULL,
  `id_user` int NOT NULL,
  `nama` varchar(100) NOT NULL,
  `no_telp` varchar(20) NOT NULL,
  `alamat` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL,
  `foto_profil` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `pelanggan`
--

INSERT INTO `pelanggan` (`id_pelanggan`, `id_user`, `nama`, `no_telp`, `alamat`, `foto_profil`) VALUES
(1, 1, 'Tashfia Aulia', '09876678', 'Santan Jambidan', 'Profil_1_20261209120048.JPG'),
(2, 3, 'Yapi', '09876', 'PotoronoYk', 'Profil_2_20261208194920.png'),
(3, 4, 'Lina', '09876543', 'lendah', 'Profil_3_20261209115908.png');

-- --------------------------------------------------------

--
-- Table structure for table `pembayaran`
--

CREATE TABLE `pembayaran` (
  `id_pembayaran` int NOT NULL,
  `id_reservasi` int NOT NULL,
  `tanggal_pembayaran` datetime NOT NULL,
  `metode_pembayaran` varchar(30) NOT NULL,
  `bukti_pembayaran` varchar(255) NOT NULL,
  `status_pembayaran` varchar(30) NOT NULL,
  `catatan_penolakan` text CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `pembayaran`
--

INSERT INTO `pembayaran` (`id_pembayaran`, `id_reservasi`, `tanggal_pembayaran`, `metode_pembayaran`, `bukti_pembayaran`, `status_pembayaran`, `catatan_penolakan`) VALUES
(1, 2, '2026-12-07 23:04:36', 'Transfer', 'Bukti_2_20261207230435.jpg', 'Lunas', NULL),
(2, 3, '2026-12-08 19:49:10', 'Transfer', 'Bukti_3_20261208194909.png', 'Lunas', NULL),
(3, 5, '2026-12-08 23:52:59', 'Transfer', 'Bukti_5_20261208235259.jpg', 'Lunas', NULL),
(4, 6, '2026-12-09 05:52:10', 'Transfer', 'Bukti_6_20261209055210.jpg', 'Lunas', NULL),
(5, 7, '2026-12-09 06:26:35', 'Transfer', 'Bukti_7_20261209062635.jpeg', 'Lunas', NULL),
(6, 8, '2026-12-09 06:26:58', 'Transfer', 'Bukti_8_20261209062657.jpg', 'Lunas', NULL),
(7, 9, '2026-12-09 10:13:34', 'Transfer', 'Bukti_9_20261209101333.png', 'Lunas', NULL),
(8, 11, '2026-12-09 12:04:07', 'Transfer', 'Bukti_11_20261209120406.jpeg', 'Menunggu Verifikasi', NULL),
(9, 10, '2026-12-09 12:04:57', 'Transfer', 'Bukti_10_20261209120457.jpeg', 'Lunas', NULL),
(10, 12, '2026-12-09 12:07:47', 'Transfer', 'Bukti_12_20261209120746.jpeg', 'Lunas', NULL),
(11, 13, '2026-12-09 13:08:18', 'Transfer', 'Bukti_13_20261209130818.jpeg', 'Lunas', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `perjalanan`
--

CREATE TABLE `perjalanan` (
  `id_perjalanan` int NOT NULL,
  `id_truk` int NOT NULL,
  `id_sopir` int NOT NULL,
  `tanggal_berangkat` datetime NOT NULL,
  `tanggal_selesai` datetime DEFAULT NULL,
  `status_perjalanan` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `perjalanan`
--

INSERT INTO `perjalanan` (`id_perjalanan`, `id_truk`, `id_sopir`, `tanggal_berangkat`, `tanggal_selesai`, `status_perjalanan`) VALUES
(3, 1, 1, '2026-12-13 22:25:00', '2026-12-09 06:28:03', 'Selesai'),
(4, 3, 3, '2026-12-08 21:29:00', '2026-12-09 06:52:18', 'Selesai'),
(5, 3, 3, '2026-12-12 19:48:09', '2026-12-09 06:27:57', 'Selesai'),
(6, 3, 3, '2026-12-10 05:50:36', '2026-12-09 06:27:50', 'Selesai'),
(7, 1, 1, '2026-12-10 06:23:28', '2026-12-14 14:59:14', 'Selesai'),
(8, 3, 3, '2026-12-10 10:10:54', '2026-12-11 10:15:33', 'Selesai'),
(9, 3, 1, '2026-12-10 13:06:33', '2026-12-14 14:59:50', 'Selesai'),
(10, 5, 1, '2026-12-11 12:02:15', '2026-12-14 14:59:34', 'Selesai');

-- --------------------------------------------------------

--
-- Table structure for table `rekening`
--

CREATE TABLE `rekening` (
  `id_rekening` int NOT NULL,
  `nama_bank` varchar(50) NOT NULL,
  `nomor_rekening` varchar(30) NOT NULL,
  `nama_pemilik` varchar(100) NOT NULL,
  `logo` varchar(255) NOT NULL,
  `status` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `rekening`
--

INSERT INTO `rekening` (`id_rekening`, `nama_bank`, `nomor_rekening`, `nama_pemilik`, `logo`, `status`) VALUES
(1, 'BRI', '123456789', 'JR Transport', 'D:\\vs\\JRtrans\\assets\\bri.png', 'Aktif'),
(2, 'BCA', '9876532', 'Jembar Rejeki', '307c3a30-d969-43c0-93ab-75cdd5210b8b.JPG', 'Tidak Aktif');

-- --------------------------------------------------------

--
-- Table structure for table `reservasi`
--

CREATE TABLE `reservasi` (
  `id_reservasi` int NOT NULL,
  `id_pelanggan` int NOT NULL,
  `id_perjalanan` int DEFAULT NULL,
  `id_tarif` int NOT NULL,
  `tanggal_reservasi` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `alamat_jemput` text NOT NULL,
  `alamat_tujuan` text NOT NULL,
  `jenis_barang` varchar(100) NOT NULL,
  `berat_barang` decimal(12,2) NOT NULL,
  `jadwal_pengiriman` datetime NOT NULL,
  `total_biaya` decimal(15,2) NOT NULL,
  `status_reservasi` varchar(30) NOT NULL,
  `catatan_penolakan` text
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `reservasi`
--

INSERT INTO `reservasi` (`id_reservasi`, `id_pelanggan`, `id_perjalanan`, `id_tarif`, `tanggal_reservasi`, `alamat_jemput`, `alamat_tujuan`, `jenis_barang`, `berat_barang`, `jadwal_pengiriman`, `total_biaya`, `status_reservasi`, `catatan_penolakan`) VALUES
(1, 1, NULL, 4, '2026-12-08 09:22:11', 'Jl.PLeret', 'Jl asia afrika', 'Pakaian', '2000.00', '2026-12-08 21:07:15', '6000000.00', 'Ditolak', 'overload'),
(2, 1, 3, 7, '2026-12-07 09:22:11', 'Jl slamet riyadi', 'kelapa gading', 'Perabot', '350.00', '2026-12-13 22:25:00', '1050000.00', 'Selesai', NULL),
(3, 2, 4, 1, '2026-12-08 09:22:11', 'jl.pleret', 'jl.slamet riyadi', 'Bahan Bangunan', '500.00', '2026-12-08 21:29:00', '500000.00', 'Selesai', NULL),
(4, 1, NULL, 6, '2026-12-08 09:22:11', 'jl slamet riyadi', 'jl kota tua', 'Buah', '1000.00', '2026-12-09 22:40:53', '1000000.00', 'Disetujui', NULL),
(5, 2, 5, 8, '2026-12-08 19:48:56', 'jl magelang', 'jl lampung', 'Pindahan', '150.00', '2026-12-12 19:48:09', '15000000.00', 'Selesai', NULL),
(6, 2, 6, 7, '2026-12-09 05:51:05', 'jsdjsd', 'adsd', 'sdsd', '3000.00', '2026-12-10 05:50:36', '6000000.00', 'Selesai', NULL),
(7, 1, 7, 3, '2026-12-09 06:23:56', 'tt', 'uy', 'uii', '3000.00', '2026-12-10 06:23:28', '7500000.00', 'Selesai', NULL),
(8, 2, 7, 3, '2026-12-09 06:24:27', 'uu', 'uy', 'yth', '400.00', '2026-12-10 06:24:10', '1000000.00', 'Selesai', NULL),
(9, 3, 8, 5, '2026-12-09 10:11:41', 'Lendah', 'Jakarta selatan', 'pindahan', '1000.00', '2026-12-10 10:10:54', '3500000.00', 'Selesai', NULL),
(10, 3, 9, 4, '2026-12-09 11:58:30', 'dfdf', 'sdsd', 'jdjs', '500.00', '2026-12-13 11:58:11', '1500000.00', 'Selesai', NULL),
(11, 3, NULL, 6, '2026-12-09 11:59:41', 'fff', 'eee', 'ee', '1200.00', '2026-12-17 11:59:14', '1200000.00', 'Disetujui', NULL),
(12, 1, 10, 4, '2026-12-09 12:02:37', 'yuyu', 'uuy', 'uyu', '700.00', '2026-12-11 12:02:15', '2100000.00', 'Selesai', NULL),
(13, 1, 9, 4, '2026-12-09 13:06:52', 'erer', 'ewewe', 'rer', '300.00', '2026-12-10 13:06:33', '900000.00', 'Selesai', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `sopir`
--

CREATE TABLE `sopir` (
  `id_sopir` int NOT NULL,
  `nama_sopir` varchar(100) NOT NULL,
  `no_telp` varchar(20) NOT NULL,
  `alamat` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `sopir`
--

INSERT INTO `sopir` (`id_sopir`, `nama_sopir`, `no_telp`, `alamat`) VALUES
(1, 'Arif Wibowo', '6288985944934', 'Jambidan'),
(3, 'Syaifullah', '6288985944934', 'Potorono Banguntapan');

-- --------------------------------------------------------

--
-- Table structure for table `surat_jalan`
--

CREATE TABLE `surat_jalan` (
  `id_surat_jalan` int NOT NULL,
  `id_perjalanan` int NOT NULL,
  `nomor_surat` varchar(50) NOT NULL,
  `tanggal_dibuat` datetime NOT NULL,
  `file_surat` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `surat_jalan`
--

INSERT INTO `surat_jalan` (`id_surat_jalan`, `id_perjalanan`, `nomor_surat`, `tanggal_dibuat`, `file_surat`) VALUES
(1, 3, 'SJ-20261208-003', '2026-12-08 19:42:40', ''),
(2, 4, 'SJ-20261208-004', '2026-12-08 19:57:20', 'D:\\KULYAH\\SJ-20261208-004.pdf'),
(3, 5, 'SJ-20261208-005', '2026-12-08 23:54:20', 'C:\\Users\\Hp\\Downloads\\SJ-20261208-005.pdf'),
(4, 6, 'SJ-20261209-006', '2026-12-09 05:53:10', ''),
(5, 7, 'SJ-20261209-007', '2026-12-09 06:28:35', 'C:\\Users\\Hp\\Downloads\\SJ-20261209-007.pdf'),
(6, 8, 'SJ-20261209-008', '2026-12-09 10:14:46', 'C:\\Users\\Hp\\Downloads\\SJ-20261209-008.pdf'),
(7, 9, 'SJ-20261209-009', '2026-12-09 13:09:49', 'C:\\Users\\Hp\\Downloads\\SJ-20261209-009.pdf'),
(8, 10, 'SJ-20261214-010', '2026-12-14 14:10:09', '');

-- --------------------------------------------------------

--
-- Table structure for table `tarif_pengiriman`
--

CREATE TABLE `tarif_pengiriman` (
  `id_tarif` int NOT NULL,
  `kota_asal` varchar(100) NOT NULL,
  `kota_tujuan` varchar(100) NOT NULL,
  `tarif_per_kg` decimal(12,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `tarif_pengiriman`
--

INSERT INTO `tarif_pengiriman` (`id_tarif`, `kota_asal`, `kota_tujuan`, `tarif_per_kg`) VALUES
(1, 'Yogyakarta', 'Solo', '1000.00'),
(2, 'Yogyakarta', 'Semarang', '1500.00'),
(3, 'Yogyakarta', 'Surabaya', '2500.00'),
(4, 'Yogyakarta', 'Bandung', '3000.00'),
(5, 'Yogyakarta', 'Jakarta', '3500.00'),
(6, 'Solo', 'Semarang', '1000.00'),
(7, 'Solo', 'Jakarta', '2000.00'),
(8, 'Yogyakarta', 'Lampung', '100000.00');

-- --------------------------------------------------------

--
-- Table structure for table `truk`
--

CREATE TABLE `truk` (
  `id_truk` int NOT NULL,
  `no_plat` varchar(15) NOT NULL,
  `kapasitas` decimal(12,2) NOT NULL,
  `status_truk` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `truk`
--

INSERT INTO `truk` (`id_truk`, `no_plat`, `kapasitas`, `status_truk`) VALUES
(1, 'AB8750BE', '5000.00', 'Tersedia'),
(3, 'AB555KL', '5000.00', 'Tersedia'),
(4, 'AB5555KK', '5000.00', 'Dalam Perawatan'),
(5, 'AB7777JK', '5000.00', 'Tersedia');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id_user` int NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `role` enum('admin','pelanggan') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id_user`, `username`, `password`, `role`) VALUES
(1, 'tesa', 'dz6+Gyp7GlVBkR18cy1kiQ==:+B7WK4gbF+KzoH1vqk/SN3a3XZGf8fiw+6Gv5V03iEs=', 'pelanggan'),
(2, 'admin', '33Iul6J5r8jObklGoxQ3Ng==:K2N23So0rxugFomNhNIYlP4eOI0H664ptGA9rwEqQj0=', 'admin'),
(3, 'piyo', 'X5wToGnk5BSjJ8STDXZtvg==:OTYyOAA3nTbNY1rV59IaqW7kccVXsTW+l79R9mbakzI=', 'pelanggan'),
(4, 'linlin', 'uVPI+13D6KE1RZ7bvpUiXw==:4Afsk1b1oYX6pias0szKG9+6em4E+qu7yeBD8tJLczw=', 'pelanggan');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `pelanggan`
--
ALTER TABLE `pelanggan`
  ADD PRIMARY KEY (`id_pelanggan`),
  ADD KEY `id_user` (`id_user`);

--
-- Indexes for table `pembayaran`
--
ALTER TABLE `pembayaran`
  ADD PRIMARY KEY (`id_pembayaran`),
  ADD KEY `id_reservasi` (`id_reservasi`);

--
-- Indexes for table `perjalanan`
--
ALTER TABLE `perjalanan`
  ADD PRIMARY KEY (`id_perjalanan`),
  ADD KEY `id_truk` (`id_truk`),
  ADD KEY `id_sopir` (`id_sopir`);

--
-- Indexes for table `rekening`
--
ALTER TABLE `rekening`
  ADD PRIMARY KEY (`id_rekening`);

--
-- Indexes for table `reservasi`
--
ALTER TABLE `reservasi`
  ADD PRIMARY KEY (`id_reservasi`),
  ADD KEY `id_pelanggan` (`id_pelanggan`),
  ADD KEY `id_perjalanan` (`id_perjalanan`),
  ADD KEY `id_tarif` (`id_tarif`);

--
-- Indexes for table `sopir`
--
ALTER TABLE `sopir`
  ADD PRIMARY KEY (`id_sopir`);

--
-- Indexes for table `surat_jalan`
--
ALTER TABLE `surat_jalan`
  ADD PRIMARY KEY (`id_surat_jalan`),
  ADD KEY `id_perjalanan` (`id_perjalanan`);

--
-- Indexes for table `tarif_pengiriman`
--
ALTER TABLE `tarif_pengiriman`
  ADD PRIMARY KEY (`id_tarif`);

--
-- Indexes for table `truk`
--
ALTER TABLE `truk`
  ADD PRIMARY KEY (`id_truk`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id_user`),
  ADD UNIQUE KEY `username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `pelanggan`
--
ALTER TABLE `pelanggan`
  MODIFY `id_pelanggan` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `pembayaran`
--
ALTER TABLE `pembayaran`
  MODIFY `id_pembayaran` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `perjalanan`
--
ALTER TABLE `perjalanan`
  MODIFY `id_perjalanan` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `rekening`
--
ALTER TABLE `rekening`
  MODIFY `id_rekening` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `reservasi`
--
ALTER TABLE `reservasi`
  MODIFY `id_reservasi` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `sopir`
--
ALTER TABLE `sopir`
  MODIFY `id_sopir` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `surat_jalan`
--
ALTER TABLE `surat_jalan`
  MODIFY `id_surat_jalan` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `tarif_pengiriman`
--
ALTER TABLE `tarif_pengiriman`
  MODIFY `id_tarif` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `truk`
--
ALTER TABLE `truk`
  MODIFY `id_truk` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id_user` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `pelanggan`
--
ALTER TABLE `pelanggan`
  ADD CONSTRAINT `pelanggan_ibfk_1` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `pembayaran`
--
ALTER TABLE `pembayaran`
  ADD CONSTRAINT `pembayaran_ibfk_1` FOREIGN KEY (`id_reservasi`) REFERENCES `reservasi` (`id_reservasi`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `perjalanan`
--
ALTER TABLE `perjalanan`
  ADD CONSTRAINT `perjalanan_ibfk_1` FOREIGN KEY (`id_truk`) REFERENCES `truk` (`id_truk`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `perjalanan_ibfk_2` FOREIGN KEY (`id_sopir`) REFERENCES `sopir` (`id_sopir`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `reservasi`
--
ALTER TABLE `reservasi`
  ADD CONSTRAINT `reservasi_ibfk_1` FOREIGN KEY (`id_perjalanan`) REFERENCES `perjalanan` (`id_perjalanan`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `reservasi_ibfk_2` FOREIGN KEY (`id_pelanggan`) REFERENCES `pelanggan` (`id_pelanggan`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `reservasi_ibfk_3` FOREIGN KEY (`id_tarif`) REFERENCES `tarif_pengiriman` (`id_tarif`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `surat_jalan`
--
ALTER TABLE `surat_jalan`
  ADD CONSTRAINT `surat_jalan_ibfk_1` FOREIGN KEY (`id_perjalanan`) REFERENCES `perjalanan` (`id_perjalanan`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

-- Run once in MySQL Workbench (or the mysql command line)
CREATE DATABASE IF NOT EXISTS minibank;
USE minibank;

CREATE TABLE IF NOT EXISTS customers
(
    id INT PRIMARY KEY AUTO_INCREMENT,
    account_no VARCHAR(50) NOT NULL UNIQUE,
    username VARCHAR(50) NOT NULL,
    password VARCHAR(100) NOT NULL,
    phone VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL,
    status VARCHAR(50) NOT NULL,
    balance DECIMAL(18,2) NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS admins
(
    id INT PRIMARY KEY AUTO_INCREMENT,
    username VARCHAR(50) NOT NULL,
    password VARCHAR(100) NOT NULL
);

INSERT INTO customers (account_no, username, password, phone, email, status)
SELECT * FROM (
    SELECT 'ACC001','ADMIN1','admin12','01711111111','admin1@gmail.com','customer' UNION ALL
    SELECT 'ACC002','ADMIN2','admin22','01722222222','admin2@gmail.com','customer' UNION ALL
    SELECT 'ACC003','ADMIN3','admin33','01733333333','admin3@gmail.com','customer'
) AS t
WHERE NOT EXISTS (SELECT 1 FROM customers);

INSERT INTO admins (username, password)
SELECT * FROM (
    SELECT 'ADMIN1','admin12' UNION ALL
    SELECT 'ADMIN2','admin22' UNION ALL
    SELECT 'ADMIN3','admin33'
) AS t
WHERE NOT EXISTS (SELECT 1 FROM admins);

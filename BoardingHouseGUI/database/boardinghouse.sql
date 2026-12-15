
-- Boarding House Management System
-- Database schema

CREATE DATABASE IF NOT EXISTS boardinghouse
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE boardinghouse;

-- Rooms
CREATE TABLE IF NOT EXISTS rooms (
    room_id INT NOT NULL AUTO_INCREMENT,
    room_number VARCHAR(20) NOT NULL,
    capacity INT NOT NULL,
    monthly_rate DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (room_id),
    UNIQUE KEY uq_rooms_room_number (room_number),
    CONSTRAINT chk_rooms_capacity CHECK (capacity >= 1),
    CONSTRAINT chk_rooms_monthly_rate CHECK (monthly_rate > 0)
) ENGINE=InnoDB;

-- Tenants
CREATE TABLE IF NOT EXISTS tenants (
    tenant_id INT NOT NULL AUTO_INCREMENT,
    full_name VARCHAR(150) NOT NULL,
    contact_number VARCHAR(30) NOT NULL,
    room_id INT NOT NULL,
    move_in_date DATE NOT NULL,
    monthly_rent DECIMAL(10,2) NOT NULL,
    is_active TINYINT(1) NOT NULL DEFAULT 1,
    move_out_date DATE DEFAULT NULL,
    PRIMARY KEY (tenant_id),
    KEY idx_tenants_room_id (room_id),
    KEY idx_tenants_is_active (is_active),
    CONSTRAINT fk_tenants_rooms
        FOREIGN KEY (room_id) REFERENCES rooms (room_id)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT chk_tenants_monthly_rent CHECK (monthly_rent >= 0),
    CONSTRAINT chk_tenants_active CHECK (is_active IN (0, 1))
) ENGINE=InnoDB;

-- Payments
CREATE TABLE IF NOT EXISTS payments (
    payment_id INT NOT NULL AUTO_INCREMENT,
    tenant_id INT NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    payment_date DATE NOT NULL,
    month_covered DATE NOT NULL,
    method VARCHAR(30) NOT NULL,
    PRIMARY KEY (payment_id),
    KEY idx_payments_tenant_id (tenant_id),
    KEY idx_payments_month_covered (month_covered),
    CONSTRAINT fk_payments_tenants
        FOREIGN KEY (tenant_id) REFERENCES tenants (tenant_id)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT chk_payments_amount CHECK (amount > 0),
    CONSTRAINT chk_payments_month_start CHECK (DAYOFMONTH(month_covered) = 1),
    CONSTRAINT chk_payments_method CHECK (method IN ('Cash', 'GCash', 'Bank Transfer'))
) ENGINE=InnoDB;

-- Users
CREATE TABLE IF NOT EXISTS users (
    user_id INT NOT NULL AUTO_INCREMENT,
    username VARCHAR(50) NOT NULL,
    password_hash VARCHAR(100) NOT NULL,
    password_salt VARCHAR(100) NOT NULL,
    iterations INT NOT NULL,
    PRIMARY KEY (user_id),
    UNIQUE KEY uq_users_username (username)
) ENGINE=InnoDB;

-- No sample records are inserted.
-- The first admin account is created by the application setup.

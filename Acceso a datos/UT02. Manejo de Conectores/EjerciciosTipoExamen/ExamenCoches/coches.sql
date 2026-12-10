DROP DATABASE IF EXISTS alquilerCoches;
CREATE DATABASE alquilerCoches CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE alquilerCoches;

-- 1. Tabla clientes
CREATE TABLE clientes (
    dni CHAR(9) NOT NULL,
    nombre VARCHAR(30) NOT NULL,
    domicilio VARCHAR(30) NOT NULL,
    puntos INT(10) UNSIGNED NOT NULL DEFAULT 0,
    CONSTRAINT PK_CLIENTES PRIMARY KEY (dni)
) ENGINE=InnoDB;

-- 2. Tabla coches
CREATE TABLE coches (
    codigo INT(10) UNSIGNED NOT NULL,
    marca VARCHAR(40) NOT NULL,
    modelo VARCHAR(40) NOT NULL,
    precioDia FLOAT NOT NULL,
    CONSTRAINT PK_COCHES PRIMARY KEY (codigo)
) ENGINE=InnoDB;

-- 3. Tabla alquileres
CREATE TABLE alquileres (
    codigoCoche INT(10) UNSIGNED NOT NULL,
    fechaAlquiler DATE NOT NULL,
    dni CHAR(9) NOT NULL,
    fechaDevolucion DATE NULL,
    CONSTRAINT PK_ALQUILERES PRIMARY KEY (codigoCoche, fechaAlquiler),
    CONSTRAINT FK_ALQUILERES_COCHE FOREIGN KEY (codigoCoche)
        REFERENCES coches (codigo)
        ON UPDATE CASCADE
        ON DELETE RESTRICT,
    CONSTRAINT FK_ALQUILERES_CLIENTE FOREIGN KEY (dni)
        REFERENCES clientes (dni)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- Datos iniciales de clientes
INSERT INTO clientes (dni, nombre, domicilio, puntos) VALUES
('12345678A', 'Juan Perez', 'Colon 345', 0),
('34562345F', 'Ana Herrero', 'Socre 120', 0),
('98765432B', 'Luis Lopez', 'Caseras 940', 0);

-- Datos iniciales de coches
INSERT INTO coches (codigo, marca, modelo, precioDia) VALUES
(1, 'Seat', 'Leon', 24.2),
(2, 'Audi', 'A4', 37.5),
(3, 'Fiat', 'Tipo', 18.8),
(4, 'Seat', 'Ibiza', 20.2),
(5, 'Audi', 'A3', 32.7),
(6, 'Fiat', '500', 22.8);

-- Datos iniciales de alquileres (con los coches 1 y 2 con fechaDevolucion NULL)
INSERT INTO alquileres (codigoCoche, fechaAlquiler, dni, fechaDevolucion) VALUES
(1, '2010-08-10', '12345678A', '2010-08-12'),
(1, '2016-06-15', '12345678A', NULL),
(2, '2016-08-10', '98765432B', '2016-08-13'),
(2, '2016-09-13', '98765432B', NULL),
(3, '2016-08-02', '34562345F', '2016-08-05');
-- ============================================================================
-- 01_DDL_Creacion_Tablas_Vistas_MySQL.sql
-- Sentencias DDL (Data Definition Language) en MySQL para el Tema 2.
-- En JDBC estas sentencias se ejecutan con executeUpdate() y devuelven 0.
-- ============================================================================

-- 1. Crear una base de datos si no existe y seleccionarla
--    IMPORTANTE: En JDBC, la BD debe existir antes de conectar a jdbc:mysql://localhost/nombre_bd
CREATE DATABASE IF NOT EXISTS emp_dept
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_spanish_ci;

USE emp_dept;

-- 2. Crear tabla padre (departamentos)
--    ENGINE=InnoDB es OBLIGATORIO en MySQL para soportar claves ajenas (FK) y transacciones.
CREATE TABLE IF NOT EXISTS departamentos (
    dept_no TINYINT(2) NOT NULL PRIMARY KEY, -- Clave primaria (no admite nulos ni duplicados)
    dnombre VARCHAR(15) NOT NULL,            -- Cadena variable hasta 15 caracteres
    loc     VARCHAR(15) DEFAULT 'MADRID'     -- Valor por defecto si no se indica
) ENGINE=InnoDB;

-- 3. Crear tabla hija (empleados) con clave ajena (FOREIGN KEY)
--    Se recomienda dar nombre a la restricción con CONSTRAINT (útil para getExportedKeys/getImportedKeys)
CREATE TABLE IF NOT EXISTS empleados (
    emp_no    SMALLINT(4) NOT NULL PRIMARY KEY,
    apellido  VARCHAR(10) NOT NULL,
    oficio    VARCHAR(10) NOT NULL,
    dir       SMALLINT,                      -- Puede ser NULL (ej. el PRESIDENTE no tiene director)
    fecha_alt DATE,                          -- Formato 'YYYY-MM-DD'
    salario   FLOAT(6,2),                    -- Hasta 4 enteros y 2 decimales (máx. 9999.99)
    comision  FLOAT(6,2),
    dept_no   TINYINT(2) NOT NULL,
    CONSTRAINT FK_DEP FOREIGN KEY (dept_no) REFERENCES departamentos(dept_no)
        ON UPDATE CASCADE                    -- Si cambia dept_no en departamentos, se actualiza aquí
        ON DELETE RESTRICT                   -- Impide borrar un departamento si tiene empleados
) ENGINE=InnoDB;

-- 4. Modificar estructura de tablas (ALTER TABLE)
-- Añadir una columna nueva
ALTER TABLE empleados ADD COLUMN email VARCHAR(50);

-- Modificar el tipo o tamaño de una columna existente
ALTER TABLE empleados MODIFY COLUMN apellido VARCHAR(20) NOT NULL;

-- Eliminar una columna
ALTER TABLE empleados DROP COLUMN email;

-- 5. Crear o reemplazar una VISTA (ejemplo de la pág. 62 de la teoría)
--    Una vista guarda una consulta SELECT como si fuera una tabla virtual.
CREATE OR REPLACE VIEW totales (dep, dnombre, nemp, media) AS
SELECT d.dept_no, d.dnombre, COUNT(e.emp_no), AVG(e.salario)
FROM departamentos d
LEFT JOIN empleados e ON e.dept_no = d.dept_no
GROUP BY d.dept_no, d.dnombre;

-- Consultar la vista creada
SELECT * FROM totales;

-- 6. Eliminar vistas o tablas (siempre primero las tablas hijas, o usar IF EXISTS)
-- DROP VIEW IF EXISTS totales;
-- DROP TABLE IF EXISTS empleados;
-- DROP TABLE IF EXISTS departamentos;

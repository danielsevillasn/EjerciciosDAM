-- ============================================================================
-- 02_DML_Insercion_Actualizacion_Borrado_MySQL.sql
-- Sentencias DML de escritura (INSERT, UPDATE, DELETE) en MySQL.
-- En JDBC se ejecutan con executeUpdate() y devuelven el nº de filas afectadas.
-- ============================================================================

USE emp_dept;

-- ----------------------------------------------------------------------------
-- 1. INSERT (Inserción de registros)
-- ----------------------------------------------------------------------------

-- Insertar indicando todas las columnas en orden
INSERT INTO departamentos VALUES (10, 'CONTABILIDAD', 'SEVILLA');

-- Insertar indicando explícitamente las columnas (recomendado)
INSERT INTO departamentos (dept_no, dnombre, loc) VALUES (50, 'MARKETING', 'VALENCIA');

-- Inserción múltiple en una sola sentencia
INSERT INTO departamentos (dept_no, dnombre, loc) VALUES
    (60, 'LOGISTICA', 'ALBACETE'),
    (70, 'SOPORTE', 'MALAGA');

-- Insertar un empleado usando la fecha actual del servidor MySQL (CURDATE()) y valor NULL
INSERT INTO empleados (emp_no, apellido, oficio, dir, fecha_alt, salario, comision, dept_no)
VALUES (8001, 'LOPEZ', 'EMPLEADO', 7782, CURDATE(), 1500.00, NULL, 10);

-- En JDBC con PreparedStatement se usa:
-- INSERT INTO empleados (emp_no, apellido, oficio, dir, fecha_alt, salario, comision, dept_no)
-- VALUES (?, ?, ?, ?, ?, ?, ?, ?);


-- ----------------------------------------------------------------------------
-- 2. UPDATE (Actualización de registros)
--    ¡CUIDADO! Sin cláusula WHERE actualiza TODAS las filas de la tabla.
-- ----------------------------------------------------------------------------

-- Subir 100 € el salario a los empleados del departamento 10 (Ejercicio 11)
UPDATE empleados
SET salario = salario + 100
WHERE dept_no = 10;

-- Subir un 10% el salario a los vendedores
UPDATE empleados
SET salario = salario * 1.10
WHERE oficio = 'VENDEDOR';

-- Actualizar varias columnas a la vez (ej. cambiar fecha y localidad)
UPDATE departamentos
SET dnombre = 'I+D', loc = 'MADRID'
WHERE dept_no = 20;

-- Actualizar la fecha de una carrera (como en SimulacroExamen opción 7)
-- UPDATE carrera SET fecha_carrera = '2026-06-15' WHERE id_carrera = 1;


-- ----------------------------------------------------------------------------
-- 3. DELETE (Borrado de registros)
--    ¡CUIDADO! Sin cláusula WHERE borra TODAS las filas de la tabla.
-- ----------------------------------------------------------------------------

-- Borrar un empleado concreto por su clave primaria
DELETE FROM empleados
WHERE emp_no = 8001;

-- Borrar un departamento sin empleados (si tuviera empleados, MySQL lanzará error de FK 1451)
DELETE FROM departamentos
WHERE dept_no = 70;

-- Diferencia importante:
-- DELETE FROM tabla;   -> Borra fila a fila, se puede deshacer con ROLLBACK (transaccional).
-- TRUNCATE TABLE tabla; -> Vacía toda la tabla de golpe (DDL), NO se puede deshacer con ROLLBACK.

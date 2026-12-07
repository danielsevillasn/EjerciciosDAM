-- ============================================================================
-- 03_Consultas_SELECT_Basicas_Y_Filtros_MySQL.sql
-- Consultas de lectura SELECT, filtros WHERE, operadores y ordenación.
-- En JDBC se ejecutan con executeQuery() y devuelven un ResultSet.
-- ============================================================================

USE emp_dept;

-- 1. Selección básica de todas las columnas o columnas concretas
SELECT * FROM departamentos;
SELECT apellido, oficio, salario FROM empleados WHERE dept_no = 10;

-- 2. Alias de columnas y valores únicos (DISTINCT)
SELECT apellido AS Empleado, salario AS "Sueldo Mensual" FROM empleados;
SELECT DISTINCT oficio FROM empleados; -- Evita oficios repetidos

-- 3. Operadores lógicos (AND, OR, NOT)
SELECT apellido, oficio, salario, dept_no
FROM empleados
WHERE dept_no = 30 AND salario > 1500;

SELECT apellido, dept_no
FROM empleados
WHERE dept_no = 10 OR dept_no = 20;

-- 4. Rangos y listas (BETWEEN, IN, NOT IN)
SELECT apellido, salario
FROM empleados
WHERE salario BETWEEN 1400 AND 3000; -- Incluye ambos extremos

SELECT apellido, dept_no
FROM empleados
WHERE dept_no IN (10, 30);

-- 5. Búsqueda por patrones con LIKE
--    '%' sustituye a 0 o más caracteres
--    '_' sustituye exactamente a 1 carácter
SELECT apellido FROM empleados WHERE apellido LIKE 'S%';   -- Empiezan por S
SELECT apellido FROM empleados WHERE apellido LIKE '%EZ';  -- Terminan en EZ
SELECT apellido FROM empleados WHERE apellido LIKE '___';  -- Tienen exactamente 3 letras (ej. REY, GIL)

-- 6. Comprobación de valores nulos (IS NULL / IS NOT NULL)
--    ¡IMPORTANTE! Nunca usar '= NULL' ni '!= NULL' en SQL, siempre IS NULL / IS NOT NULL.
SELECT apellido, comision
FROM empleados
WHERE comision IS NULL;

SELECT apellido, comision
FROM empleados
WHERE comision IS NOT NULL AND comision > 0;

-- 7. Ordenación (ORDER BY) y límite de filas (LIMIT)
--    ASC = ascendente (por defecto), DESC = descendente
SELECT apellido, salario
FROM empleados
ORDER BY salario DESC, apellido ASC;

-- Obtener solo los 3 empleados que más cobran (propio de MySQL)
SELECT apellido, salario
FROM empleados
ORDER BY salario DESC
LIMIT 3;

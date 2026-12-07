-- ============================================================================
-- 04_Consultas_Multitabla_Agregacion_Subconsultas_MySQL.sql
-- Funciones de grupo, GROUP BY, HAVING, JOINs y subconsultas (muy típico de examen).
-- ============================================================================

USE emp_dept;

-- ----------------------------------------------------------------------------
-- 1. FUNCIONES DE AGREGACIÓN (resumen múltiples filas en un único valor)
-- ----------------------------------------------------------------------------
SELECT
    COUNT(*)        AS total_empleados,   -- Cuenta todas las filas
    COUNT(comision) AS con_comision,      -- Cuenta solo las filas donde comision NO es NULL
    SUM(salario)    AS masa_salarial,
    AVG(salario)    AS salario_medio,
    MAX(salario)    AS salario_maximo,
    MIN(salario)    AS salario_minimo
FROM empleados;


-- ----------------------------------------------------------------------------
-- 2. AGRUPACIONES (GROUP BY) Y FILTRO DE GRUPOS (HAVING)
--    WHERE filtra filas ANTES de agrupar.
--    HAVING filtra grupos DESPUÉS de agrupar.
-- ----------------------------------------------------------------------------
SELECT
    dept_no,
    COUNT(*)     AS num_empleados,
    AVG(salario) AS media_salarial
FROM empleados
GROUP BY dept_no
HAVING COUNT(*) >= 3; -- Solo departamentos con 3 o más empleados


-- ----------------------------------------------------------------------------
-- 3. CONSULTAS MULTITABLA (INNER JOIN y LEFT JOIN)
-- ----------------------------------------------------------------------------

-- INNER JOIN: devuelve solo filas que tienen coincidencia en ambas tablas
SELECT e.emp_no, e.apellido, e.oficio, d.dnombre, d.loc
FROM empleados e
INNER JOIN departamentos d ON e.dept_no = d.dept_no;

-- LEFT JOIN: devuelve TODOS los departamentos, incluso si tienen 0 empleados
-- (Por ejemplo, el departamento 40 PRODUCCIÓN aparecerá con 0 empleados)
SELECT d.dept_no, d.dnombre, COUNT(e.emp_no) AS num_empleados, AVG(e.salario) AS media
FROM departamentos d
LEFT JOIN empleados e ON e.dept_no = d.dept_no
GROUP BY d.dept_no, d.dnombre;


-- ----------------------------------------------------------------------------
-- 4. SUBCONSULTAS (consultas anidadas dentro de otra consulta)
-- ----------------------------------------------------------------------------

-- Ejemplo Ejercicio 1b: empleado(s) con salario máximo y nombre de su departamento
SELECT e.apellido, e.salario, d.dnombre
FROM empleados e
JOIN departamentos d ON e.dept_no = d.dept_no
WHERE e.salario = (SELECT MAX(salario) FROM empleados);

-- Empleados que cobran más que la media de toda la empresa
SELECT apellido, salario
FROM empleados
WHERE salario > (SELECT AVG(salario) FROM empleados);

-- Departamentos que NO tienen ningún empleado asignado (útil antes de borrar)
SELECT dept_no, dnombre
FROM departamentos
WHERE dept_no NOT IN (SELECT DISTINCT dept_no FROM empleados);

-- Comprobar cuántos hijos tiene un registro antes de borrar (Simulacro opción 6)
-- SELECT COUNT(*) FROM inscripcion WHERE id_carrera = ?;
